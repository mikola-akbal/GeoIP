#pragma once

#include "generic.h"

enum symbol_encoding {
	/* SUEUF - Simple Unique Extensible Unicode Format */
	encoding_sueuf,
	/* UTF-16 Intel byte order ("little-endian"), Microsoft wchar_t */
	encoding_utf16_le,
	encoding_microsoft_wchar_t = encoding_utf16_le,
	/* char */
	encoding_char
};

/*	Converts from char (US-ASCII, 0x00 - 0x7F) to wchar_t.
	output_length - length of output buffer in symbols.
	If output buffer is not enough, converts so much symbols as possible, and returns false.
	If non US-ASCII symbol found (0x80 - 0xFF) sets bit 7 of this symbol to zero, on finish returns false.
	In case of symbol 0x80, it is replaced by space - for avoiding string break.
	Always (if output_buffer_length > 0) null-terminates output string.
*/
bool convert_char_to_wchar_t(const char * input, wchar_t * output, const uint output_buffer_length);

/*	Converts from wchar_t to char (US-ASCII, 0x00 - 0x7F).
	output_length - length of output buffer in bytes.
	If output buffer is not enough, converts so much symbols as possible, and returns false.
	If non US-ASCII symbol found (code > 0x7F) sets bit 7 and higher to zero, on finish returns false.
	If low 7 bits are zero, symbol is replaced by space - for avoiding string break.
	Always (if output_buffer_length > 0) null-terminates output string.
*/
bool convert_wchar_t_to_char(const wchar_t * input, char * output, const uint output_buffer_length);

/*	Appends wchar_t string securely. Returns true if everything is OK.
	If destination buffer is too small, appends much symbols as possible, and returns false.
	Always null-terminates string (if wcslen(destination) < destination_buffer_length).
*/
bool wchar_t_append(wchar_t * destination, const uint destination_buffer_length, const wchar_t * append);

/*	Appends char string securely. Returns true if everything is OK.
	If destination buffer is too small, appends much symbols as possible, and returns false.
	Always null-terminates string (if strlen(destination) < destination_buffer_length).
*/
bool char_append(char * destination, const uint destination_buffer_length, const char * append);

/*	Searches for memory in memory. Returns pointer if block is found, null otherwise */
extern "C" byte * memory_search(const byte * memory, const uint memory_length, const byte * search, const uint search_length);

extern "C" uint16 swap16(const uint16 value);
extern "C" uint32 swap32(const uint32 value);
extern "C" uint64 swap64(const uint64 value);
