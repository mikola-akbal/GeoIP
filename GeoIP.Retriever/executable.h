#pragma once

#include "generic.h"

typedef struct {
	wchar_t * path;
	/* With slash at end */
	wchar_t * folder;
	wchar_t * name;
} executable_structure;

extern executable_structure * executable;

bool executable_initialize();
proc executable_release();
