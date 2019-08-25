INCLUDE cpuid.inc

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;--------------------------------------------------------------------------------------------------------------------------------------------------------------
; uint64 time_stamp_counter();
;--------------------------------------------------------------------------------------------------------------------------------------------------------------
	PUBLIC time_stamp_counter
	time_stamp_counter PROC

		; if(Time Stamp Counter is not present in this processor) goto no_rdtsc
		mov al, byte ptr cpuid_tsc
		test al, al
		jz no_rdtsc

			; The time stamp disable (TSD) flag in register CR4 restricts the use of the RDTSC instruction as follows.
			; When the flag is clear, the RDTSC instruction can be executed at any privilege level; when the flag is set,
			; the instruction can only be executed at privilege level 0.
			;
			; MOV r64, CR4 - This instruction can be executed only when the current privilege level is 0.

			; Reads the current value of the processor’s time-stamp counter (a 64-bit MSR) into the EDX:EAX registers. The EDX
			; register is loaded with the high-order 32 bits of the MSR and the EAX register is loaded with the low-order 32 bits.
			; (On processors that support the Intel 64 architecture, the high-order 32 bits of each of RAX and RDX are cleared.)
			rdtsc

			; move edx to high half of rdx
			shl rdx, 32
			; rax |= rdx
			or rax, rdx
			ret

	no_rdtsc:

		; time_stamp = 0
		xor rax, rax
		ret

	time_stamp_counter ENDP
;--------------------------------------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






