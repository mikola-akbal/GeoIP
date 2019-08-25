#include "generic.h"
#include "mutexes.h"

namespace Windows {
	#include "targetver.h"
	#include <windows.h>
}

proc
mutex_initialize(mutex_body * mutex, const uint32 spin_count){
	Windows::InitializeCriticalSection((Windows::LPCRITICAL_SECTION)mutex);
	Windows::SetCriticalSectionSpinCount((Windows::LPCRITICAL_SECTION)mutex, spin_count);
}

proc
mutex_release(mutex_body * mutex){
	Windows::DeleteCriticalSection((Windows::LPCRITICAL_SECTION)mutex);
}

proc
mutex_lock(mutex_body * mutex){
	Windows::EnterCriticalSection((Windows::LPCRITICAL_SECTION)mutex);
}

proc
mutex_unlock(mutex_body * mutex){
	Windows::LeaveCriticalSection((Windows::LPCRITICAL_SECTION)mutex);
}
