; extern "C" bool cpuid_supported;
EXTERN cpuid_supported: BYTE
; extern "C" bool cpuid_aes;
EXTERN cpuid_aes: BYTE
; extern "C" bool cpuid_tsc;
EXTERN cpuid_tsc: BYTE
; extern "C" bool cpuid_sse;
EXTERN cpuid_sse: BYTE
; extern "C" bool cpuid_sse2;
EXTERN cpuid_sse2: BYTE
; extern "C" bool cpuid_rdrand;
EXTERN cpuid_rdrand: BYTE
; extern "C" bool cpuid_popcnt;
EXTERN cpuid_popcnt: BYTE
; extern "C" bool cpuid_avx;
EXTERN cpuid_avx: BYTE
; extern "C" bool cpuid_sha;
EXTERN cpuid_sha: BYTE
; extern "C" bool cpuid_bmi1;
EXTERN cpuid_bmi1: BYTE
; extern "C" bool cpuid_bmi2;
EXTERN cpuid_bmi2: BYTE
; extern "C" bool cpuid_avx512f;
EXTERN cpuid_avx512f: BYTE

; Presence of combinations of specified extensions

; extern "C" bool cpuid_sse2_aes;
EXTERN cpuid_sse2_aes: BYTE
; extern "C" bool cpuid_sse2_sha;
EXTERN cpuid_sse2_sha: BYTE
