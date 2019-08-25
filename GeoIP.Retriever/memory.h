#pragma once

#include "generic.h"

/*	Memory allocation and free.

	Free is secure by default - before returning block to heap, memory is set to zero.
	If you don't need it - set "zero" to false.

	Every allocated block is prepended with header that contains common_length and levelling.
	Length of header is at least 16 bytes. If levelling is greater than 16, header
	length is equal to levelling.

	common_length = header_length + length;

	|--------------------------------------------------|---------------------------|
	|                      header                      |                           |
	|---------|-------------------|--------------------|           block           |
	|         |   common_length   |      levelling     |                           |
	| padding |    sizeof(uint)   |    sizeof(uint)    |        length bytes       |
	|         |    4 or 8 bytes   |    4 or 8 bytes    |                           |
	|---------|-------------------|--------------------|---------------------------|
						                                ^
	                                                    |
	                            this address is returned by memory_allocate_levelling()
*/

byte * memory_allocate_levelling(const uint length, const uint levelling);
byte * memory_allocate(const uint length);

proc memory_free(generic * address, const bool erase = true);
