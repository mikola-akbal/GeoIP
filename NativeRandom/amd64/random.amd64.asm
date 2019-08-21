INCLUDE cpuid.inc

; uint64 random_residue_wrapped();
EXTERN random_residue_wrapped: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;--------------------------------------------------------------------------------------------------------------------------------------------------------------
; uint64 random();
;--------------------------------------------------------------------------------------------------------------------------------------------------------------
	PUBLIC random
	random PROC

	;********** RDRAND ********************************************************************

		; if(!cpuid_rdrand) jump to residue
		mov al, byte ptr cpuid_rdrand
		test al, al
		jz residue

			; rax = rdrand()
			rdrand rax
			; if(CF == 1) jump to exit - value is OK
			jc exit

			; if(CF == 0) - value is not returned because of one of three reasons:
			; 1) failures in the random number generator circuitry;
			; 2) statistically anomalous data occurring by chance;
			; 3) exceeding the rate of the random number generator under heavy load.
			; In these cases we do limited number of repeats

			; count_register = 10
			mov rcx, 10

	rdrand_loop:

			; rax = rdrand()
			rdrand rax
			; if(CF == 1) jump to exit - value is OK
			jc exit
			; jump to rdrand_loop while(--rcx)
			loop rdrand_loop

	;********** RESIDUE *******************************************************************

	residue:

		; rax = random_residue();
		call random_residue_wrapped

	exit:

		ret

	random ENDP
;--------------------------------------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






