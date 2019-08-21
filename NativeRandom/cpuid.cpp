#include "generic.h"

extern "C" bool cpuid_supported = false;
extern "C" bool cpuid_aes = false;
extern "C" bool cpuid_tsc = false;
extern "C" bool cpuid_sse = false;
extern "C" bool cpuid_sse2 = false;
extern "C" bool cpuid_rdrand = false;
extern "C" bool cpuid_popcnt = false;
extern "C" bool cpuid_avx = false;
extern "C" bool cpuid_sha = false;
extern "C" bool cpuid_bmi1 = false;
extern "C" bool cpuid_bmi2 = false;
extern "C" bool cpuid_avx512f = false;

/* Presence of combinations of specified extensions */
extern "C" bool cpuid_sse2_aes = false;
extern "C" bool cpuid_sse2_sha = false;

extern "C" proc cpuid_retreive();

proc
cpuid_initialize(){
	cpuid_retreive();

	if(cpuid_sse2 && cpuid_aes) cpuid_sse2_aes = true;
	if(cpuid_sse2 && cpuid_sha) cpuid_sse2_sha = true;
}
