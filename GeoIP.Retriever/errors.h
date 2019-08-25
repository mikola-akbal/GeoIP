#pragma once

#include "generic.h"

proc errors_initialize();
proc errors_release();

/*	This flag is set to "true" when error() is executed.
	Functions that are called by error() use it for avoiding recursive calling of error().
*/
extern bool execution_of_error;

/*	Main function that writes error message */
extern "C" proc error(const char * message);

proc error(const char * message0, const char * message1);
proc error(const char * message0, const char * message1, const char * message2);

proc error(const wchar_t * message);
proc error(const wchar_t * message0, const wchar_t * message1);
proc error(const wchar_t * message0, const wchar_t * message1, const wchar_t * message2);

proc error_uint64(const char * string, const uint64 value);
proc error_hexadecimal(const char * string, const uint64 value);
proc error_real64(const char * string, const real64 value);
proc error_memory(const char * string, const byte * memory, const uint length);

extern "C" proc error_errno();

proc error_last();
extern "C" proc error_wsa();
proc error_common_dialog();
