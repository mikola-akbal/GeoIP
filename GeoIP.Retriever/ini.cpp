#define _CRT_SECURE_NO_WARNINGS
#include <string.h>
#include <stdlib.h>

#include "generic.h"
#include "files.h"
#include "memory.h"
#include "errors.h"
#include "sockets.h"
#include "sueuf.h"

bool
ini_read(const wchar_t * path, const sueuf * section, const sueuf * key, sueuf * value, const uint value_buffer_length){
	if(value_buffer_length == 0) { error("ini_read(sueuf *) - incorrect parameter: (value_buffer_length == 0)"); return false; }

	bool result = false;

	file_handle file = null;
	sueuf * ini = null;

	do {
		bool exist;
		if(!does_file_exist(path, &exist)){
			error("ini_read(sueuf *) - error in does_file_exist()");
			break;
		}

		/* Absence of ini file is typical situation - don't report */
		if(!exist) break;

		file = file_open(path, access_read, share_read);
		if(!file){
			error(L"ini_read(sueuf *) - error in file_open(). path = \"", path, L"\"");
			break;
		}

		uint64 length64;
		if(!file_get_length(file, &length64)) { error("ini_read(file) - error in file_get_length()"); break; }
		uint32 length = (uint32)length64;

		ini = (sueuf *)memory_allocate(length + sizeof(byte) * 2); /* Additional space for null-termination characters */
		if(!ini) { error("ini_read(sueuf *) - error in memory_allocate()"); break; }

		if(!file_set_position(file, file_begin, 0)) { error("ini_read(file) - error in file_set_position()"); break; }

		uint32 bytes_read;
		if(!file_read(file, (byte *)ini, length, &bytes_read)) { error("ini_read(file) - error in file_read()"); break; }

		if(bytes_read != length) { error("ini_read(sueuf *) - bytes_read != length"); break; }

		/*	Null-termination characters after file text.
			Two - for secure text ending: single zero byte can be last byte of multibyte sequence.
		*/
		*((byte *)ini + length + 0) = 0;
		*((byte *)ini + length + 1) = 0;

		const uint64 buffer_length = 256;
		byte buffer[buffer_length];
		buffer[0] = 0;

		if(!sueuf_append(buffer, buffer_length, (sueuf *)"[")) { error("ini_read(sueuf *) - error in sueuf_append() - 1"); break; }
		if(!sueuf_append(buffer, buffer_length, section)) { error("ini_read(sueuf *) - error in sueuf_append() - 2"); break; }
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"]")) { error("ini_read(sueuf *) - error in sueuf_append() - 3"); break; }

		sueuf * section_begin = sueuf_search(ini, buffer);
		if(!section_begin) break;

		sueuf * section_body = section_begin + sueuf_length_in_bytes(buffer);

		sueuf * section_end = sueuf_search(section_body, (sueuf *)"[");
		if(section_end) *section_end = 0;

		buffer[0] = 0;
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"\r\n")) { error("ini_read(sueuf *) - error in sueuf_append() - 4"); break; }
		if(!sueuf_append(buffer, buffer_length, key)) { error("ini_read(sueuf *) - error in sueuf_append() - 5"); break; }
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"=")) { error("ini_read(sueuf *) - error in sueuf_append() - 6"); break; }

		sueuf * key_begin = sueuf_search(section_body, buffer);
		if(!key_begin) break;

		sueuf * value_begin = key_begin + sueuf_length_in_bytes(buffer);

		sueuf * value_end = sueuf_search(value_begin, (sueuf *)"\r\n");
		if(value_end) *value_end = 0;

		value[0] = 0;
		if(!sueuf_append(value, value_buffer_length, value_begin)) { error("ini_read(sueuf *) - error in sueuf_append() - 7"); break; }

		result = true;
	} while(null);

	file_close(file);
	memory_free(ini);

	return result;
}

bool
ini_read(const wchar_t * path, const sueuf * section, const sueuf * key, wchar_t * value, const uint value_buffer_length){
	bool result = false;

	sueuf * buffer = null;

	do {
		bool exist;
		if(!does_file_exist(path, &exist)){
			error("ini_read(wchar_t *) - error in does_file_exist()");
			break;
		}

		/* Absence of ini file is typical situation - don't report */
		if(!exist) break;

		uint buffer_length = value_buffer_length * 3; /* UTF-16LE needs maximum 3 bytes in SUEUF */

		buffer = (sueuf *)memory_allocate(buffer_length);
		if(!buffer){
			error_uint64("ini_read(wchar_t *) - error in memory_allocate(). buffer_length = ", buffer_length);
			break;
		}

		if(!ini_read(path, section, key, buffer, buffer_length)){
			/* Absence of value in ini file is typical situation - don't report */
			break;
		}

		if(!convert_sueuf_to_utf_16_le(buffer, value, value_buffer_length)){
			error("ini_read(wchar_t *) - error in convert_sueuf_to_utf_16_le()");
			break;
		}

		result = true;
	} while(null);

	memory_free(buffer);

	return result;
}

bool
ini_write(const wchar_t * path, const sueuf * section, const sueuf * key, const sueuf * value){
	bool result = false;

	file_handle file = null;
	sueuf * original = null;
	sueuf * modified = null;

	do {
		file = file_open(path, access_read_write, share_none);
		if(!file){
			error(L"ini_write(sueuf *) - error in file_open(). path = \"", path, L"\"");
			break;
		}

		uint64 original_length64;
		if(!file_get_length(file, &original_length64)) { error("ini_write(sueuf *) - error in file_get_length()"); break; }

		uint32 original_length = (uint32)original_length64;

		original = (sueuf *)memory_allocate(original_length + sizeof(byte) * 2); /* Additional space for null-termination characters */
		if(!original) { error("ini_write(sueuf *) - error in memory_allocate(original)"); break; }

		uint32 bytes_read;
		if(!file_read(file, (byte *)original, original_length, &bytes_read)) { error("ini_write(sueuf *) - error in file_read()"); break; }

		if(bytes_read != original_length) { error("ini_write(sueuf *) - bytes_read != original_length"); break; }

		/* Null-termination caracters after ini text */
		original[original_length + 0] = 0;
		original[original_length + 1] = 0;

		uint section_length = sueuf_length_in_bytes(section) + 2 * sizeof(byte); /* [section] */
		uint key_length = sueuf_length_in_bytes(key) + sizeof(byte); /* key= */
		uint value_length = sueuf_length_in_bytes(value);
		uint modified_length = original_length
									+ 2 * sizeof(byte) /* \r\n */
									+ section_length
									+ 2 * sizeof(byte) /* \r\n */
									+ key_length
									+ value_length
									+ 2 * sizeof(byte) /* \r\n */
									+ 1 * sizeof(byte) /* null termination */
									+ 20 * sizeof(byte); /* to be sure that space is sufficient */

		modified = (sueuf *)memory_allocate(modified_length);
		if(!modified) { error("ini_write(sueuf *) - error in memory_allocate(modified)"); break; }

		const uint buffer_length = 256;
		byte buffer[buffer_length];
		buffer[0] = 0;

		if(!sueuf_append(buffer, buffer_length, (sueuf *)"[")) { error("ini_write(sueuf *) - error in sueuf_append() - 01"); break; }
		if(!sueuf_append(buffer, buffer_length, section)) { error("ini_write(sueuf *) - error in sueuf_append() - 02"); break; }
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"]")) { error("ini_write(sueuf *) - error in sueuf_append() - 03"); break; }

		sueuf * section_begin = sueuf_search(original, buffer); /* [section] */
		if(!section_begin){
			modified[0] = 0;
			/* copy entire original ini to modified */
			if(!sueuf_append(modified, modified_length, original)) { error("ini_write(sueuf *) - error in sueuf_append() - 04"); break; }
			/* new line */
			if(sueuf_length_in_bytes(original)) if(!sueuf_append(modified, modified_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 05"); break; }
			/* [section] */
			if(!sueuf_append(modified, modified_length, buffer)) { error("ini_write(sueuf *) - error in sueuf_append() - 06"); break; }
			/* new line */
			if(!sueuf_append(modified, modified_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 07"); break; }
			/* key */
			if(!sueuf_append(modified, modified_length, key)) { error("ini_write(sueuf *) - error in sueuf_append() - 08"); break; }
			/* = */
			if(!sueuf_append(modified, modified_length, (sueuf *)"=")) { error("ini_write(sueuf *) - error in sueuf_append() - 09"); break; }
			/* value */
			if(!sueuf_append(modified, modified_length, value)) { error("ini_write(sueuf *) - error in sueuf_append() - 10"); break; }
			/* new line */
			if(!sueuf_append(modified, modified_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 11"); break; }

			if(!file_set_length(file, 0)) { error("ini_write(sueuf *) - error in file_set_length() - 1"); break; }
			if(!file_set_position(file, file_begin, 0)) { error("ini_write(sueuf *) - error in file_set_position() - 1"); break; }
			if(!file_write(file, (byte *)modified, (uint32)sueuf_length_in_bytes(modified))) { error("ini_write(sueuf *) - error in file_write() - 1"); break; }

			result = true;
			break;
		}

		sueuf * section_body = section_begin + sueuf_length_in_bytes(buffer);
		sueuf * section_end = sueuf_search(section_body, (sueuf *)"[");

		buffer[0] = 0;
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 12"); break; }
		if(!sueuf_append(buffer, buffer_length, key)) { error("ini_write(sueuf *) - error in sueuf_append() - 13"); break; }
		if(!sueuf_append(buffer, buffer_length, (sueuf *)"=")) { error("ini_write(sueuf *) - error in sueuf_append() - 14"); break; }

		sueuf * key_begin = sueuf_search(section_body, buffer);
		if(!key_begin || (section_end && key_begin && key_begin > section_end)){
			/* memcpy original until section body */
			uint64 original_length_until_section_body = section_body - original;
			memcpy(modified, original, (uint)original_length_until_section_body);
			modified[original_length_until_section_body] = 0;
			/* \r\nkey= */
			if(!sueuf_append(modified, modified_length, buffer)) { error("ini_write(sueuf *) - error in sueuf_append() - 15"); break; }
			/* value */
			if(!sueuf_append(modified, modified_length, value)) { error("ini_write(sueuf *) - error in sueuf_append() - 16"); break; }
			/* new line */
			if(*section_body != '\r') if(!sueuf_append(modified, modified_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 17"); break; }
			/* residue of original ini - beginning from section_body */
			if(!sueuf_append(modified, modified_length, section_body)) { error("ini_write(sueuf *) - error in sueuf_append() - 18"); break; }

			if(!file_set_length(file, 0)) { error("ini_write(sueuf *) - error in file_set_length() - 2"); break; }
			if(!file_set_position(file, file_begin, 0)) { error("ini_write(sueuf *) - error in file_set_position() - 2"); break; }
			if(!file_write(file, (byte *)modified, (uint32)sueuf_length_in_bytes(modified))) { error("ini_write(sueuf *) - error in file_write() - 2"); break; }

			result = true;
			break;
		}

		sueuf * value_body = key_begin + sueuf_length_in_bytes(buffer);
		sueuf * value_end = sueuf_search(value_body, (sueuf *)"\r\n");

		/* memcpy original until value body */
		uint64 original_length_until_value_body = value_body - original;
		memcpy(modified, original, (uint)original_length_until_value_body);
		modified[original_length_until_value_body] = 0;
		/* value */
		if(!sueuf_append(modified, modified_length, value)) { error("ini_write(sueuf *) - error in sueuf_append() - 19"); break; }

		if(value_end){
			/* residue of original ini - beginning from value_end */
			if(!sueuf_append(modified, modified_length, value_end)) { error("ini_write(sueuf *) - error in sueuf_append() - 20"); break; }
		}
		else{
			/* new line */
			if(!sueuf_append(modified, modified_length, (sueuf *)"\r\n")) { error("ini_write(sueuf *) - error in sueuf_append() - 21"); break; }
		}

		if(!file_set_length(file, 0)) { error("ini_write(sueuf *) - error in file_set_length() - 3"); break; }
		if(!file_set_position(file, file_begin, 0)) { error("ini_write(sueuf *) - error in file_set_position() - 3"); break; }
		if(!file_write(file, (byte *)modified, (uint32)sueuf_length_in_bytes(modified))) { error("ini_write(sueuf *) - error in file_write() - 3"); break; }

		result = true;
	} while(null);

	file_close(file);
	memory_free(original);
	memory_free(modified);

	return result;
}

bool
ini_write(const wchar_t * path, const sueuf * section, const sueuf * key, const wchar_t * value){
	bool result = false;

	sueuf * buffer = null;

	do {
		uint value_length = wcslen(value);
		uint buffer_length = value_length * 3; /* UTF-16LE needs maximum 3 bytes in SUEUF */

		buffer = (sueuf *)memory_allocate(buffer_length);
		if(!buffer){
			error_uint64("ini_write(wchar_t *) - error in memory_allocate(). buffer_length = ", buffer_length);
			break;
		}

		if(!convert_utf_16_le_to_sueuf(value, buffer, buffer_length)){
			error("ini_write(wchar_t *) - error in convert_utf_16_le_to_sueuf()");
			break;
		}

		if(!ini_write(path, section, key, buffer)){
			error("ini_write(wchar_t *) - error in ini_write(wchar_t *, sueuf *)");
			break;
		}

		result = true;
	} while(null);

	memory_free(buffer);

	return result;
}

bool
ini_read_uint32(const wchar_t * path, const sueuf * section, const sueuf * key, uint32 * value){
	bool exist;
	if(!does_file_exist(path, &exist)){
		error("ini_read_uint32() - error in does_file_exist()");
		return false;
	}

	/* Absence of ini file is typical situation - don't report */
	if(!exist) return false;

	const uint32 buffer_length = 40;
	byte buffer[buffer_length];

	if(!ini_read(path, section, key, (sueuf *)buffer, buffer_length)){
		/* Absence of value in ini file is typical situation - don't report */
		return false;
	}

	*value = (uint32)atoi((char *)buffer);

	return true;
}

bool
ini_write_uint32(const wchar_t * path, const sueuf * section, const sueuf * key, const uint32 value){
	const uint32 buffer_length = 40;
	char buffer[buffer_length];

	_itoa(value, buffer, 10);

	buffer[buffer_length - 1] = 0;
	normalize_char_to_sueuf(buffer);

	if(!ini_write(path, section, key, (sueuf *)buffer)){
		error("ini_write_uint32() - error in ini_write(sueuf *)");
		return false;
	}

	return true;
}

bool
ini_read_ipv4(const wchar_t * path, const sueuf * section, const sueuf * key, uint32 * address){
	bool exist;
	if(!does_file_exist(path, &exist)){
		error("ini_read_ipv4() - error in does_file_exist()");
		return false;
	}

	/* Absence of ini file is typical situation - don't report */
	if(!exist) return false;

	const uint32 buffer_length = 40;
	byte buffer[buffer_length];

	if(!ini_read(path, section, key, (sueuf *)buffer, buffer_length)){
		/* Absence of value in ini file is typical situation - don't report */
		return false;
	}

	if(!string_to_address((char *)buffer, address)){
		error("ini_read_ipv4() - error in string_to_address()");
		return false;
	}

	return true;
}
