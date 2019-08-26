#pragma once

#include "generic.h"

typedef struct {
	/* Полный путь */
	wchar_t * Path;

	/* Папка, содержащая исполнимый файл, со слэшем на конце */
	wchar_t * Folder;

	/* Имя файла */
	wchar_t * Name;

	/* Расширение вместе с точкой */
	wchar_t * Extension;

	/* Имя файла без расширения */
	wchar_t * NameWithoutExtension;
} ExecutableStructure;

extern ExecutableStructure * Executable;

bool ExecutableInitialize();
proc ExecutableRelease();
