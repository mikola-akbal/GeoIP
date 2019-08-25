; extern "C" proc error_wsa();
EXTERN error_wsa: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;-------------------------------------------------------------------------------------------------------------------------------
; extern "C" proc error_wsa_wrapped();
;-------------------------------------------------------------------------------------------------------------------------------
	PUBLIC error_wsa_wrapped
	error_wsa_wrapped PROC

		; save rbp and rsp
		push rbp
		mov rbp, rsp

		; allocate registers shadow area
		sub rsp, 4 * 8
		; align rsp to 16 bytes boundary
		and rsp, not 15

		; error_wsa();
		call error_wsa

		; restore rbp and rsp
		mov rsp, rbp
		pop rbp

		ret

	error_wsa_wrapped ENDP
;-------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






