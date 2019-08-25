#pragma once

#include "generic.h"

/* Call it on application startup */
proc cpuid_initialize();

/*	"The ID flag (bit 21) in the EFLAGS register indicates support for the "cpuid" instruction.
	If a software procedure can set and clear this flag, the processor executing the procedure
	supports the "cpuid" instruction."
*/
extern "C" bool cpuid_supported;

/*	AES-NI - AES New Instruction Set
	Proposed by Intel in March 2008
	Starting from Westmere microarchitecture - January 2010

	cpuid(eax = 1) => ecx[bit 25] - AES-NI
*/
extern "C" bool cpuid_aes;

/* cpuid(eax = 1) => edx[bit 4] - Time Stamp Counter */
extern "C" bool cpuid_tsc;

/* cpuid(eax = 1) => edx[bit 25] - SSE */
extern "C" bool cpuid_sse;

/* cpuid(eax = 1) => edx[bit 26] - SSE2 */
extern "C" bool cpuid_sse2;

/*	RDRAND - Intel on-chip hardware random number generator
	Ivy Bridge - 2012.

	cpuid(eax = 1) => ecx[bit 30] - RDRAND
*/
extern "C" bool cpuid_rdrand;

/*	POPCNT - Population count (number of bits set to 1)
	Starting from Nehalem microarchitecture - November 2008

	cpuid(eax = 1) => ecx[bit 23] - POPCNT
*/
extern "C" bool cpuid_popcnt;

/*	AVX - Advanced Vector Extensions
	Starting from Sandy Bridge microarchitecture - January 2011

	cpuid(eax = 1) => ecx[bit 28] - AVX
*/
extern "C" bool cpuid_avx;

/*	Intel SHA extensions
	Introduced on Intel Goldmont microarchitecture
	Apollo Lake - April 2016
	Cannon Lake - May 2018

	cpuid(eax = 7, ecx = 0) => ebx[bit 29] - SHA-NI
*/
extern "C" bool cpuid_sha;

/*	Intel Bit Manipulation Instructions
	Starting from Haswell microarchitecture - June 2013

	cpuid(eax = 7, ecx = 0) => ebx[bit 3] - BMI1
	cpuid(eax = 7, ecx = 0) => ebx[bit 8] - BMI2
*/
extern "C" bool cpuid_bmi1;
extern "C" bool cpuid_bmi2;

/*	AVX512F - AVX-512 Foundation
	Proposed by Intel in July 2013
	Skylake microarchitecture - August 2015
	Xeon Phi x200 - June 2016

	cpuid(eax = 7, ecx = 0) => ebx[bit 16] - AVX512F
*/
extern "C" bool cpuid_avx512f;

/* Presence of combinations of specified extensions */
extern "C" bool cpuid_sse2_aes;
extern "C" bool cpuid_sse2_sha;
