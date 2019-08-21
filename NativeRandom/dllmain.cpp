// dllmain.cpp : Определяет точку входа для приложения DLL.
#include "pch.h"

#include "cpuid.h"
#include "random.h"

BOOL APIENTRY DllMain( HMODULE hModule,
					   DWORD  ul_reason_for_call,
					   LPVOID lpReserved
					 )
{
	if (ul_reason_for_call == DLL_PROCESS_ATTACH)
	{
		cpuid_initialize();
		random_initialize();
	}

	return TRUE;
}
