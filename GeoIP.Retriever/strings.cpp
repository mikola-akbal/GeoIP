#include <string.h>
#include <wchar.h>

#include "errors.h"
#include "strings.h"

bool
convert_char_to_wchar_t(const char * input, wchar_t * output, const uint output_buffer_length){
	if(output_buffer_length == 0){
		error("convert_char_to_wchar_t() - output_buffer_length == 0");
		return false;
	}

	bool result = true;

	uint input_length = strlen(input);
	uint conversion_length = input_length;

	if(input_length > output_buffer_length - 1){
		conversion_length = output_buffer_length - 1;
		error("convert_char_to_wchar_t() - input_length > output_buffer_length - 1");
		result = false;
	}

	for(uint i = 0; i < conversion_length; i++){
		char current = input[i];
		if(current & 0x80){
			current &= 0x7F;
			error("convert_char_to_wchar_t() - non US-ASCII symbol found, bit 7 is set to 0");
			/* For avoiding string break in case of symbol 0x80 - replace it with space */
			if(!current){
				current = ' ';
				error("convert_char_to_wchar_t() - symbol 0x80 after setting bit 7 to 0 was replaced by space - for avoiding string break");
			}
			result = false;
		}
		output[i] = current;
	}

	output[conversion_length] = 0;

	return result;
}

bool
convert_wchar_t_to_char(const wchar_t * input, char * output, const uint output_buffer_length){
	if(output_buffer_length == 0){
		error("convert_wchar_t_to_char() - output_buffer_length == 0");
		return false;
	}

	bool result = true;

	uint input_length = wcslen(input);
	uint conversion_length = input_length;

	if(input_length > output_buffer_length - 1){
		conversion_length = output_buffer_length - 1;
		error("convert_wchar_t_to_char() - input_length > output_buffer_length - 1");
		result = false;
	}

	for(uint i = 0; i < conversion_length; i++){
		wchar_t current = input[i];
		if(current > (wchar_t)0x7F){
			current &= (wchar_t)0x7F;
			error("convert_wchar_t_to_char() - non US-ASCII symbol found, bit 7 and higher are set to 0");
			/* For avoiding string break in case of symbol with low 7 bits equal to 0 - replace it with space */
			if(!current){
				current = L' ';
				error_hexadecimal("convert_wchar_t_to_char() - symbol with low 7 bits equal to 0 was replaced by space - for avoiding string break. Symbol = ", (uint64)input[i]);
			}
			result = false;
		}
		output[i] = (char)current;
	}

	output[conversion_length] = 0;

	return result;
}

bool
wchar_t_append(wchar_t * destination, const uint destination_buffer_length, const wchar_t * append){
	uint destination_length = wcslen(destination);

	if(destination_length >= destination_buffer_length){
		if(!execution_of_error) { error("wchar_t_append() - invalid parameter: destination_length >= destination_buffer_length"); }
		return false;
	}

	uint append_length = wcslen(append);

	bool result;
	uint copy_length;
	if(destination_length + append_length + 1 <= destination_buffer_length){
		copy_length = append_length;
		result = true;
	}
	else {
		if(!execution_of_error) { error("wchar_t_append() - destination buffer is too small, append string is truncated"); }
		copy_length = destination_buffer_length - destination_length - 1;
		result = false;
	}

	memcpy(destination + destination_length, append, copy_length * sizeof(wchar_t));
	destination[destination_length + copy_length] = 0;

	return result;
}

bool
char_append(char * destination, const uint destination_buffer_length, const char * append){
	uint destination_length = strlen(destination);

	if(destination_length >= destination_buffer_length){
		if(!execution_of_error) { error("char_append() - invalid parameter: destination_length >= destination_buffer_length"); }
		return false;
	}

	uint append_length = strlen(append);

	bool result;
	uint copy_length;
	if(destination_length + append_length + 1 <= destination_buffer_length){
		copy_length = append_length;
		result = true;
	}
	else {
		if(!execution_of_error) { error("char_append() - destination buffer is too small, append string is truncated"); }
		copy_length = destination_buffer_length - destination_length - 1;
		result = false;
	}

	memcpy(destination + destination_length, append, copy_length * sizeof(char));
	destination[destination_length + copy_length] = 0;

	return result;
}

/* Microsoft Visual Studio x86-64 */
#if defined(_M_AMD64)
	/* Realization in assembler module */
#else

extern "C"
byte *
memory_search(const byte * memory, const uint memory_length, const byte * search, const uint search_length){
	if(memory_length < search_length) return null;

	const byte * last = memory + memory_length - search_length;
	uint segments = search_length / sizeof(uint);
	uint residue = search_length % sizeof(uint);

	for(; memory <= last; memory++){
		bool nested_continue = false;
		for(uint index = 0; index < segments; index++){
			if(*((uint *)memory + index) != *((uint *)search + index)){
				nested_continue = true;
				break;
			}
		}
		if(nested_continue) continue;

		for(uint index = 0; index < residue; index++){
			if(*(memory + segments * sizeof(uint) + index) != *(search + segments * sizeof(uint) + index)){
				nested_continue = true;
				break;
			}
		}
		if(nested_continue) continue;

		return (byte *)memory;
	}

	return null;
}

extern "C"
uint16
swap16(const uint16 value){
	uint16 result;

	*((uint8 *)&result + 0) = *((uint8 *)&value + 1);
	*((uint8 *)&result + 1) = *((uint8 *)&value + 0);

	return result;
}

extern "C"
uint32
swap32(const uint32 value){
	uint32 result;

	*((uint8 *)&result + 0) = *((uint8 *)&value + 3);
	*((uint8 *)&result + 1) = *((uint8 *)&value + 2);
	*((uint8 *)&result + 2) = *((uint8 *)&value + 1);
	*((uint8 *)&result + 3) = *((uint8 *)&value + 0);

	return result;
}

extern "C"
uint64
swap64(const uint64 value){
	uint64 result;

	*((uint8 *)&result + 0) = *((uint8 *)&value + 7);
	*((uint8 *)&result + 1) = *((uint8 *)&value + 6);
	*((uint8 *)&result + 2) = *((uint8 *)&value + 5);
	*((uint8 *)&result + 3) = *((uint8 *)&value + 4);
	*((uint8 *)&result + 4) = *((uint8 *)&value + 3);
	*((uint8 *)&result + 5) = *((uint8 *)&value + 2);
	*((uint8 *)&result + 6) = *((uint8 *)&value + 1);
	*((uint8 *)&result + 7) = *((uint8 *)&value + 0);

	return result;
}

#endif
