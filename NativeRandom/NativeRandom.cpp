#include "generic.h"
#include "random.h"

extern "C" __declspec(dllexport) uint64 __stdcall NextUInt64()
{
	return random();
}
