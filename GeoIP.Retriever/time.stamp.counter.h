#pragma once

#include "generic.h"

/*	Reads Time Stamp Counter (assembler instruction RDTSC).

	"The processor monotonically increments the time-stamp counter 64-bit MSR every clock cycle
	and resets it to 0 whenever the processor is reset".
*/
extern "C" uint64 time_stamp_counter();
