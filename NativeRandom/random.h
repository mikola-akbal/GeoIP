#pragma once

#include "generic.h"

/*	Sources of random value in order of preference:

	0)  RDRAND - if processor supports this instruction (appeared in 2012), it is used for generation.
	    If it fails - next point.

	1)  rand_s() - more or less cryptografically secure. If it fails - next point.

	2) rand() - the least secure variant. Sequence of generated numbers is deterministic.

*/

proc random_initialize();
extern "C" uint64 random();
