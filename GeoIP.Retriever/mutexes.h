#pragma once

#include "generic.h"

/*	Wrapping of Windows critical sections.
	These mutexes can be used only by the threads of single process.

	****************************************************************************
	WinBase.h: typedef RTL_CRITICAL_SECTION CRITICAL_SECTION;
	****************************************************************************
	WinNT.h:

	typedef struct _RTL_CRITICAL_SECTION {
		PRTL_CRITICAL_SECTION_DEBUG DebugInfo;

		//
		//  The following three fields control entering and exiting the critical
		//  section for the resource
		//

		LONG LockCount;
		LONG RecursionCount;
		HANDLE OwningThread;        // from the thread's ClientId->UniqueThread
		HANDLE LockSemaphore;
		ULONG_PTR SpinCount;        // force size on 64-bit systems when packed
	} RTL_CRITICAL_SECTION, *PRTL_CRITICAL_SECTION;
	****************************************************************************

	Length of this structure depends on target platform - because of pointers.
*/

#if defined(_WIN64)
	typedef struct {
		byte filler[40];
	} mutex_body;
#else
	typedef struct {
		byte filler[24];
	} mutex_body;
#endif

/*	The spin count is useful for critical sections of short duration that can experience high levels of contention.
	Contention for the critical section is constant, and each thread makes an expensive call to the WaitForSingleObject function.
	If the spin count is set properly, the calling thread does not immediately call WaitForSingleObject when contention occurs.
	Instead, the calling thread can acquire ownership of the critical section if it is released during the spin operation.

	You can improve performance significantly by choosing a small spin count for a critical section of short duration.
	The heap manager uses a spin count of roughly 4000 for its per-heap critical sections.
	This gives great performance and scalability in almost all worst-case scenarios.
*/
proc mutex_initialize(mutex_body * mutex, const uint32 spin_count = 4000);

proc mutex_release(mutex_body * mutex);

proc mutex_lock(mutex_body * mutex);
proc mutex_unlock(mutex_body * mutex);
