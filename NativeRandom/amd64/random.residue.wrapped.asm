; uint64 random_residue();
EXTERN random_residue: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;--------------------------------------------------------------------------------------------------------------------------------------------------------------
; uint64 random_residue_wrapped();
;--------------------------------------------------------------------------------------------------------------------------------------------------------------
	PUBLIC random_residue_wrapped
	random_residue_wrapped PROC

		; save rbp and rsp
		push rbp
		mov rbp, rsp

		; allocate registers shadow area
		sub rsp, 4 * 8
		; align rsp to 16 bytes boundary
		and rsp, not 15

		; rax = random_residue();
		call random_residue

		; restore rbp and rsp
		mov rsp, rbp
		pop rbp

		ret

	random_residue_wrapped ENDP
;--------------------------------------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






