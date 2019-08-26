#define _CRT_SECURE_NO_WARNINGS
#define _CRT_NON_CONFORMING_SWPRINTFS
#include <stdio.h>
#include <stdarg.h>
#include <string.h>
#include <errno.h>

namespace Windows {
	#include "targetver.h"
	#include <windows.h>
}

#include "generic.h"
#include "time.h"
#include "strings.h"
#include "sueuf.h"
#include "files.h"
#include "mutexes.h"
#include "executable.h"
#include "errors.h"

static
mutex_body
mutex;

static
bool
initialized = false;

bool
execution_of_error = false;

proc
errors_initialize(){
	if(initialized) return;

	mutex_initialize(&mutex);
	initialized = true;
}

proc
errors_release(){
	if(!initialized) return;

	mutex_release(&mutex);
	initialized = false;
}

static
proc
error(const symbol_encoding encoding, const uint32 count, ...){
	if(initialized) mutex_lock(&mutex);

	execution_of_error = true;

	va_list strings;
	va_start(strings, count);

	file_handle file = null;

	do {
		const uint32 file_name_length = 4 * 1024;

		wchar_t file_name[file_name_length];

		file_name[0] = 0;
		if (Executable) {
			if (!wchar_t_append(file_name, file_name_length, Executable->Folder)) break;
			if (!wchar_t_append(file_name, file_name_length, Executable->NameWithoutExtension)) break;
			if (!wchar_t_append(file_name, file_name_length, L".")) break;
		}
		if(!wchar_t_append(file_name, file_name_length, L"errors.sueuf.txt")) break;

		file = file_open(file_name, access_write, share_read);
		if(!file) break;

		if(!file_set_position(file, file_end, 0)) break;

		const uint32 buffer_length = 1024;
		char buffer[buffer_length];

		milli_seconds current_time;
		if(!milliseconds_since_unix_epoch(&current_time)) { current_time.seconds = 0; current_time.milliseconds = 0; }

		time_fields fields;
		if(!seconds_to_local_time(current_time.seconds, &fields)) memset(&fields, 0, sizeof(fields));

		snprintf(buffer, buffer_length, "%04u.%02u.%02u %02u:%02u:%02u.%03u - ", fields.year, fields.month, fields.day, fields.hour, fields.minute, fields.second, current_time.milliseconds);
		buffer[buffer_length - 1] = 0;
		normalize_char_to_sueuf(buffer);
		if(!file_write(file, (byte *)buffer, (uint32)sueuf_length_in_bytes((sueuf *)buffer))) break;

		bool nested_break = false;
		for(uint32 i = 0; i < count; i++){
			if(encoding == encoding_char){
				const char * string = va_arg(strings, const char *);
				buffer[0] = 0;
				char_append(buffer, buffer_length, string);
				normalize_char_to_sueuf(buffer);
				if(!file_write(file, (byte *)buffer, (uint32)sueuf_length_in_bytes((sueuf *)buffer))) { nested_break = true; break; }
			}
			else if(encoding == encoding_microsoft_wchar_t){
				const wchar_t * string = va_arg(strings, const wchar_t *);
				convert_utf_16_le_to_sueuf(string, (sueuf *)buffer, buffer_length);
				if(!file_write(file, (byte *)buffer, (uint32)sueuf_length_in_bytes((sueuf *)buffer))) { nested_break = true; break; }
			}
		}
		if(nested_break) break;

		const char * new_line = "\r\n";
		if(!file_write(file, (byte *)new_line, (uint32)sueuf_length_in_bytes((sueuf *)new_line))) break;

		break;
	} while(true);

	file_close(file);
	va_end(strings);

	execution_of_error = false;

	if(initialized) mutex_unlock(&mutex);
}

extern "C"
proc
error(const char * message) { error(encoding_char, 1, message); }

proc
error(const char * message0, const char * message1) { error(encoding_char, 2, message0, message1); }

proc
error(const char * message0, const char * message1, const char * message2) { error(encoding_char, 3, message0, message1, message2); }

proc
error(const wchar_t * message) { error(encoding_microsoft_wchar_t, 1, message); }

proc
error(const wchar_t * message0, const wchar_t * message1) { error(encoding_microsoft_wchar_t, 2, message0, message1); }

proc
error(const wchar_t * message0, const wchar_t * message1, const wchar_t * message2) { error(encoding_microsoft_wchar_t, 3, message0, message1, message2); }

proc
error_uint64(const char * string, const uint64 value){
	const uint32 buffer_length = 50;
	char buffer[buffer_length];
	snprintf(buffer, buffer_length, "%llu", value);
	buffer[buffer_length - 1] = 0;
	error(string, buffer);
}

proc
error_hexadecimal(const char * string, const uint64 value){
	const uint32 buffer_length = 50;
	char buffer[buffer_length];
	snprintf(buffer, buffer_length, "0x%llX", value);
	buffer[buffer_length - 1] = 0;
	error(string, buffer);
}

proc
error_real64(const char * string, const real64 value){
	const uint32 buffer_length = 400;
	char buffer[buffer_length];
	snprintf(buffer, buffer_length, "%.15lf", value);
	buffer[buffer_length - 1] = 0;
	error(string, buffer);
}

proc
error_memory(const char * string, const byte * memory, const uint length){
	const uint buffer_length = 8 * 1024;
	char buffer[buffer_length];

	uint memory_length = less(length, (buffer_length - 1) / 2);

	for(uint index = 0; index < memory_length; index++){
		uint8 low = memory[index] & 0x0F;
		if(low < 10)  buffer[2 * (memory_length - index) - 1] = 0x30 + low;
		else          buffer[2 * (memory_length - index) - 1] = 0x41 + low - 10;

		uint8 high = memory[index] >> 4;
		if(high < 10) buffer[2 * (memory_length - index) - 2] = 0x30 + high;
		else          buffer[2 * (memory_length - index) - 2] = 0x41 + high - 10;
	}

	buffer[2 * memory_length] = 0;

	error(string, buffer);
}

static
const char *
errno_names_0_42[] = {
"",					//[ 0]
"EPERM",			//[ 1]
"ENOENT",			//[ 2]
"ESRCH",			//[ 3]
"EINTR",			//[ 4]
"EIO",				//[ 5]
"ENXIO",			//[ 6]
"E2BIG",			//[ 7]
"ENOEXEC",			//[ 8]
"EBADF",			//[ 9]
"ECHILD",			//[10]
"EAGAIN",			//[11]
"ENOMEM",			//[12]
"EACCES",			//[13]
"EFAULT",			//[14]
"",					//[15]
"EBUSY",			//[16]
"EEXIST",			//[17]
"EXDEV",			//[18]
"ENODEV",			//[19]
"ENOTDIR",			//[20]
"EISDIR",			//[21]
"EINVAL",			//[22]
"ENFILE",			//[23]
"EMFILE",			//[24]
"ENOTTY",			//[25]
"",					//[26]
"EFBIG",			//[27]
"ENOSPC",			//[28]
"ESPIPE",			//[29]
"EROFS",			//[30]
"EMLINK",			//[31]
"EPIPE",			//[32]
"EDOM",				//[33]
"ERANGE",			//[34]
"",					//[35]
"EDEADLK",			//[36]
"",					//[37]
"ENAMETOOLONG",		//[38]
"ENOLCK",			//[39]
"ENOSYS",			//[40]
"ENOTEMPTY",		//[41]
"EILSEQ"			//[42]
};

static
const char *
errno_name_80 = "STRUNCATE";

static
const char *
errno_names_100_140[] = {
"EADDRINUSE",		//[100]
"EADDRNOTAVAIL",	//[101]
"EAFNOSUPPORT",		//[102]
"EALREADY",			//[103]
"EBADMSG",			//[104]
"ECANCELED",		//[105]
"ECONNABORTED",		//[106]
"ECONNREFUSED",		//[107]
"ECONNRESET",		//[108]
"EDESTADDRREQ",		//[109]
"EHOSTUNREACH",		//[110]
"EIDRM",			//[111]
"EINPROGRESS",		//[112]
"EISCONN",			//[113]
"ELOOP",			//[114]
"EMSGSIZE",			//[115]
"ENETDOWN",			//[116]
"ENETRESET",		//[117]
"ENETUNREACH",		//[118]
"ENOBUFS",			//[119]
"ENODATA",			//[120]
"ENOLINK",			//[121]
"ENOMSG",			//[122]
"ENOPROTOOPT",		//[123]
"ENOSR",			//[124]
"ENOSTR",			//[125]
"ENOTCONN",			//[126]
"ENOTRECOVERABLE",	//[127]
"ENOTSOCK",			//[128]
"ENOTSUP",			//[129]
"EOPNOTSUPP",		//[130]
"EOTHER",			//[131]
"EOVERFLOW",		//[132]
"EOWNERDEAD",		//[133]
"EPROTO",			//[134]
"EPROTONOSUPPORT",	//[135]
"EPROTOTYPE",		//[136]
"ETIME",			//[137]
"ETIMEDOUT",		//[138]
"ETXTBSY",			//[139]
"EWOULDBLOCK"		//[140]
};

static
const char *
errno_messages[] = {
"No error",								//[ 0]
"Operation not permitted",				//[ 1]
"No such file or directory",			//[ 2]
"No such process",						//[ 3]
"Interrupted function call",			//[ 4]
"Input/output error",					//[ 5]
"No such device or address",			//[ 6]
"Arg list too long",					//[ 7]
"Exec format error",					//[ 8]
"Bad file descriptor",					//[ 9]
"No child processes",					//[10]
"Resource temporarily unavailable",		//[11]
"Not enough space",						//[12]
"Permission denied",					//[13]
"Bad address",							//[14]
"Unknown error",						//[15]
"Resource device",						//[16]
"File exists",							//[17]
"Improper link",						//[18]
"No such device",						//[19]
"Not a directory",						//[20]
"Is a directory",						//[21]
"Invalid argument",						//[22]
"Too many open files in system",		//[23]
"Too many open files",					//[24]
"Inappropriate I/O control operation",	//[25]
"Unknown error",						//[26]
"File too large",						//[27]
"No space left on device",				//[28]
"Invalid seek",							//[29]
"Read-only file system",				//[30]
"Too many links",						//[31]
"Broken pipe",							//[32]
"Domain error",							//[33]
"Result too large",						//[34]
"Unknown error",						//[35]
"Resource deadlock avoided",			//[36]
"Unknown error",						//[37]
"Filename too long",					//[38]
"No locks available",					//[39]
"Function not implemented",				//[40]
"Directory not empty",					//[41]
"Illegal byte sequence"					//[42]
};

extern "C"
proc
error_errno(){
	int saved_errno = errno;
	error_uint64("errno = ", saved_errno);

	const char * errno_name = "";
	if(saved_errno >= 0 && saved_errno <= 42) errno_name = errno_names_0_42[saved_errno];
	else if(saved_errno == 80) errno_name = errno_name_80;
	else if(saved_errno >= 100 && saved_errno <= 140) errno_name = errno_names_100_140[saved_errno - 100];
	error("errno_name = ", errno_name);

	const char * errno_message = "Unknown error";
	if(saved_errno >= 0 && saved_errno <= 42) errno_message = errno_messages[saved_errno];
	error("errno_message = ", errno_message);
}

static
proc
error_format_message(const uint32 error_code){
	const uint32 buffer_length = 512;
	wchar_t buffer[buffer_length];
	/* MAKELANGID(LANG_ENGLISH, SUBLANG_ENGLISH_US) */
	Windows::DWORD language_id = (((Windows::WORD)(SUBLANG_ENGLISH_US)) << 10) | (Windows::WORD)(LANG_ENGLISH);
	Windows::DWORD result = Windows::FormatMessageW(FORMAT_MESSAGE_FROM_SYSTEM | FORMAT_MESSAGE_IGNORE_INSERTS, null, error_code, language_id, (Windows::LPWSTR)buffer, buffer_length, null);
	if(!result) return;

	buffer[buffer_length - 1] = 0;
	uint message_length = wcslen(buffer);
	if(message_length > 2){
		if(buffer[message_length - 1] == '\n') buffer[message_length - 1] = 0;
		if(buffer[message_length - 2] == '\r') buffer[message_length - 2] = 0;
	}

	error(L"error_message = ", buffer);
}

proc
error_last(){
	uint32 last_error = Windows::GetLastError();
	error_uint64("GetLastError() = ", last_error);
	error_format_message(last_error);
}

extern "C"
proc
error_wsa(){
	#pragma comment(lib, "Ws2_32.lib")
	uint32 wsa_last_error = Windows::WSAGetLastError();
	error_uint64("WSAGetLastError() = ", wsa_last_error);
	error_format_message(wsa_last_error);
}

static
const char *
common_dialog_error_names_0001_000C[] = {
	"CDERR_STRUCTSIZE",			/* [0x0001] */
	"CDERR_INITIALIZATION",		/* [0x0002] */
	"CDERR_NOTEMPLATE",			/* [0x0003] */
	"CDERR_NOHINSTANCE",		/* [0x0004] */
	"CDERR_LOADSTRFAILURE",		/* [0x0005] */
	"CDERR_FINDRESFAILURE",		/* [0x0006] */
	"CDERR_LOADRESFAILURE",		/* [0x0007] */
	"CDERR_LOCKRESFAILURE",		/* [0x0008] */
	"CDERR_MEMALLOCFAILURE",	/* [0x0009] */
	"CDERR_MEMLOCKFAILURE",		/* [0x000A] */
	"CDERR_NOHOOK",				/* [0x000B] */
	"CDERR_REGISTERMSGFAIL"		/* [0x000C] */
};

static
const char *
common_dialog_error_messages_0001_000C[] = {
	/* [0x0001] */
	"The lStructSize member of the initialization structure for the corresponding common dialog box is invalid.",
	/* [0x0002] */
	"The common dialog box function failed during initialization. This error often occurs when sufficient memory is not available.",
	/* [0x0003] */
	"The ENABLETEMPLATE flag was set in the Flags member of the initialization structure for the corresponding common dialog box, but you failed to provide a corresponding template.",
	/* [0x0004] */
	"The ENABLETEMPLATE flag was set in the Flags member of the initialization structure for the corresponding common dialog box, but you failed to provide a corresponding instance handle.",
	/* [0x0005] */
	"The common dialog box function failed to load a specified string.",
	/* [0x0006] */
	"The common dialog box function failed to find a specified resource.",
	/* [0x0007] */
	"The common dialog box function failed to load a specified resource.",
	/* [0x0008] */
	"The common dialog box function failed to lock a specified resource.",
	/* [0x0009] */
	"The common dialog box function was unable to allocate memory for internal structures.",
	/* [0x000A] */
	"The common dialog box function was unable to lock the memory associated with a handle.",
	/* [0x000B] */
	"The ENABLEHOOK flag was set in the Flags member of the initialization structure for the corresponding common dialog box, but you failed to provide a pointer to a corresponding hook procedure.",
	/* [0x000C] */
	"The RegisterWindowMessage function returned an error code when it was called by the common dialog box function."
};

static
const char *
common_dialog_error_names_1001_100C[] = {
	"PDERR_SETUPFAILURE",		/* [0x1001] */
	"PDERR_PARSEFAILURE",		/* [0x1002] */
	"PDERR_RETDEFFAILURE",		/* [0x1003] */
	"PDERR_LOADDRVFAILURE",		/* [0x1004] */
	"PDERR_GETDEVMODEFAIL",		/* [0x1005] */
	"PDERR_INITFAILURE",		/* [0x1006] */
	"PDERR_NODEVICES",			/* [0x1007] */
	"PDERR_NODEFAULTPRN",		/* [0x1008] */
	"PDERR_DNDMMISMATCH",		/* [0x1009] */
	"PDERR_CREATEICFAILURE",	/* [0x100A] */
	"PDERR_PRINTERNOTFOUND",	/* [0x100B] */
	"PDERR_DEFAULTDIFFERENT"	/* [0x100C] */
};

static
const char *
common_dialog_error_messages_1001_100C[] = {
	/* [0x1001] */
	"The PrintDlg function failed to load the required resources.",
	/* [0x1002] */
	"The PrintDlg function failed to parse the strings in the [devices] section of the WIN.INI file.",
	/* [0x1003] */
	"The PD_RETURNDEFAULT flag was specified in the Flags member of the PRINTDLG structure, but the hDevMode or hDevNames member was not NULL.",
	/* [0x1004] */
	"The PrintDlg function failed to load the device driver for the specified printer.",
	/* [0x1005] */
	"The printer driver failed to initialize a DEVMODE structure.",
	/* [0x1006] */
	"The PrintDlg function failed during initialization, and there is no more specific extended error code to describe the failure. This is the generic default error code for the function.",
	/* [0x1007] */
	"No printer drivers were found.",
	/* [0x1008] */
	"A default printer does not exist.",
	/* [0x1009] */
	"The data in the DEVMODE and DEVNAMES structures describes two different printers.",
	/* [0x100A] */
	"The PrintDlg function failed when it attempted to create an information context.",
	/* [0x100B] */
	"The [devices] section of the WIN.INI file did not contain an entry for the requested printer.",
	/* [0x100C] */
	"You called the PrintDlg function with the DN_DEFAULTPRN flag specified in the wDefault member of the DEVNAMES structure, but the printer described by the other structure members did not match the current default printer. This error occurs when you store the DEVNAMES structure, and the user changes the default printer by using the Control Panel.	To use the printer described by the DEVNAMES structure, clear the DN_DEFAULTPRN flag and call PrintDlg again. To use the default printer, replace the DEVNAMES structure(and the structure, if one exists) with NULL; and call PrintDlg again."
};

static
const char *
common_dialog_error_names_2001_2002[] = {
	"CFERR_NOFONTS",			/* [0x2001] */
	"CFERR_MAXLESSTHANMIN"		/* [0x2002] */
};

static
const char *
common_dialog_error_messages_2001_2002[] = {
	/* [0x2001] */
	"No fonts exist.",
	/* [0x2002] */
	"The size specified in the nSizeMax member of the CHOOSEFONT structure is less than the size specified in the nSizeMin member."
};

static
const char *
common_dialog_error_names_3001_3003[] = {
	"FNERR_SUBCLASSFAILURE",	/* [0x3001] */
	"FNERR_INVALIDFILENAME",	/* [0x3002] */
	"FNERR_BUFFERTOOSMALL"		/* [0x3003] */
};

static
const char *
common_dialog_error_messages_3001_3003[] = {
	/* [0x3001] */
	"An attempt to subclass a list box failed because sufficient memory was not available.",
	/* [0x3002] */
	"A file name is invalid.",
	/* [0x3003] */
	"The buffer pointed to by the lpstrFile member of the OPENFILENAME structure is too small for the file name specified by the user. The first two bytes of the lpstrFile buffer contain an integer value specifying the size required to receive the full name, in characters."
};

static
const char *
common_dialog_error_name_4001 = "FRERR_BUFFERLENGTHZERO";

static
const char *
common_dialog_error_message_4001 = "A member of the FINDREPLACE structure points to an invalid buffer.";

static
const char *
common_dialog_error_name_FFFF = "CDERR_DIALOGFAILURE";

static
const char *
common_dialog_error_message_FFFF = "The dialog box could not be created. The common dialog box function's call to the DialogBox function failed. For example, this error occurs if the common dialog box call specifies an invalid window handle.";

proc
error_common_dialog(){
	uint32 error_code = Windows::CommDlgExtendedError();
	error_uint64("CommDlgExtendedError() = ", error_code);
	error_format_message(error_code);

	const char * name = "";
	if(error_code >= 0x0001 && error_code <= 0x000C) name = common_dialog_error_names_0001_000C[error_code - 0x0001];
	else if(error_code >= 0x1001 && error_code <= 0x100C) name = common_dialog_error_names_1001_100C[error_code - 0x1001];
	else if(error_code >= 0x2001 && error_code <= 0x2002) name = common_dialog_error_names_2001_2002[error_code - 0x2001];
	else if(error_code >= 0x3001 && error_code <= 0x3003) name = common_dialog_error_names_3001_3003[error_code - 0x3001];
	else if(error_code == 0x4001) name = common_dialog_error_name_4001;
	else if(error_code == 0xFFFF) name = common_dialog_error_name_FFFF;
	error("common dialog error_name = ", name);

	const char * message = "";
	if(error_code >= 0x0001 && error_code <= 0x000C) message = common_dialog_error_messages_0001_000C[error_code - 0x0001];
	else if(error_code >= 0x1001 && error_code <= 0x100C) message = common_dialog_error_messages_1001_100C[error_code - 0x1001];
	else if(error_code >= 0x2001 && error_code <= 0x2002) message = common_dialog_error_messages_2001_2002[error_code - 0x2001];
	else if(error_code >= 0x3001 && error_code <= 0x3003) message = common_dialog_error_messages_3001_3003[error_code - 0x3001];
	else if(error_code == 0x4001) message = common_dialog_error_message_4001;
	else if(error_code == 0xFFFF) message = common_dialog_error_message_FFFF;
	error("common dialog error_message = ", message);
}
