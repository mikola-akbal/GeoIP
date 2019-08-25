#include "generic.h"
#include "errors.h"
#include "time.stamp.counter.h"

namespace Windows {
	/* rand_s depends on the RtlGenRandom API, which is only available in Windows XP and later. */
	#define _CRT_RAND_S
	#include <stdlib.h>
}

proc
random_initialize(){
	Windows::srand((unsigned int)time_stamp_counter());
}

extern "C"
uint64
random_residue(){
	uint64 result;

	uint32 half;

	if(Windows::rand_s(&half)){
		error_errno();
		error("random_residue() - error in Windows::rand_s()");
		*((uint16 *)&half + 0) = (uint16)Windows::rand();
		*((uint16 *)&half + 1) = (uint16)Windows::rand();
	}

	result = (uint64)half << 32;

	if(Windows::rand_s(&half)){
		error_errno();
		error("random_residue() - error in Windows::rand_s()");
		*((uint16 *)&half + 0) = (uint16)Windows::rand();
		*((uint16 *)&half + 1) = (uint16)Windows::rand();
	}

	result |= (uint64)half;

	return result;
}
