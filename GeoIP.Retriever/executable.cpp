#include <string.h>
#include <stdio.h>
#include <stdlib.h>

namespace Windows {
	#include "targetver.h"
	#include <windows.h>
}

#include "generic.h"
#include "errors.h"
#include "memory.h"
#include "strings.h"
#include "executable.h"

ExecutableStructure *
Executable = null;

/* Length of buffers in symbols */
#define path_buffer_length (4 * 1024)
#define folder_buffer_length path_buffer_length
#define name_buffer_length (512)
#define ExtensionBufferLength name_buffer_length
#define NameWithoutExtensionBufferLength name_buffer_length

bool
ExecutableInitialize(){
	if(Executable) return true;

	bool result = false;

	do {
		const uint64 common_length = sizeof(ExecutableStructure)
									+ path_buffer_length * sizeof(wchar_t)
									+ folder_buffer_length * sizeof(wchar_t)
									+ name_buffer_length * sizeof(wchar_t)
									+ ExtensionBufferLength * sizeof(wchar_t)
									+ NameWithoutExtensionBufferLength * sizeof(wchar_t);

		byte * common = memory_allocate(common_length);
		if(!common){
			error_uint64("executable_initialize() - error in memory_allocate(). common_length = ", common_length);
			break;
		}

		uint offset = 0;

		Executable = (ExecutableStructure *)(common + offset);
		offset += sizeof(ExecutableStructure);

		Executable->Path = (wchar_t *)(common + offset);
		offset += path_buffer_length * sizeof(wchar_t);

		Executable->Folder = (wchar_t *)(common + offset);
		offset += folder_buffer_length * sizeof(wchar_t);

		Executable->Name = (wchar_t *)(common + offset);
		offset += name_buffer_length * sizeof(wchar_t);

		Executable->Extension = (wchar_t *)(common + offset);
		offset += ExtensionBufferLength * sizeof(wchar_t);

		Executable->NameWithoutExtension = (wchar_t *)(common + offset);
		//offset += NameWithoutExtensionBufferLength * sizeof(wchar_t);

		/* executable->path[0] = 0; - no, because it will be filled by GetModuleFileNameW() */
		Executable->Folder[0] = 0;
		Executable->Name[0] = 0;
		Executable->Extension[0] = 0;
		Executable->NameWithoutExtension[0] = 0;

		uint32 count = Windows::GetModuleFileNameW(null, Executable->Path, path_buffer_length);
		if(!count){
			error_last();
			error("executable_initialize() - error in Windows::GetModuleFileNameW()");
			break;
		}

		if(count >= path_buffer_length) count = path_buffer_length - 1;
		Executable->Path[count] = 0;

		/* Copy path to folder */
		if(!wchar_t_append(Executable->Folder, folder_buffer_length, Executable->Path)){
			error("executable_initialize() - error in wchar_t_append() - 1");
			break;
		}

		int32 index = (int32)count;
		while(--index >= 0) if(Executable->Folder[index] == '\\') break;
		if(index < 0){
			error(L"executable_initialize() - strange: it is not possible to find \"\\\" in the path returned by Windows::GetModuleFileNameW() = \"", Executable->Folder, L"\"");
			break;
		}

		/* Copy name of executable */
		if(!wchar_t_append(Executable->Name, name_buffer_length, Executable->Folder + index + 1)){
			error("executable_initialize() - error in wchar_t_append() - 2");
			break;
		}

		/* End folder after slash */
		Executable->Folder[index + 1] = 0;

		if (!wchar_t_append(Executable->NameWithoutExtension, NameWithoutExtensionBufferLength, Executable->Name)) {
			error("executable_initialize() - error in wchar_t_append() - 3");
			break;
		}

		// Ищем последнюю точку в имени файла
		wchar_t * LastDotPointer = wcsrchr(Executable->NameWithoutExtension, L'.');

		// Если точка в имени файла присуцтвует
		if (LastDotPointer) {
			if (!wchar_t_append(Executable->Extension, ExtensionBufferLength, LastDotPointer)) {
				error("executable_initialize() - error in wchar_t_append() - 4");
				break;
			}

			*LastDotPointer = 0;
		}

		result = true;
	} while(null);

	if(!result) ExecutableRelease();

	return result;
}

proc
ExecutableRelease(){
	if(!Executable) return;

	memory_free(Executable);
	Executable = null;
}
