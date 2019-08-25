; extern "C" proc error_errno();
EXTERN error_errno: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;-------------------------------------------------------------------------------------------------------------------------------
; extern "C" proc error_errno_wrapped();
;-------------------------------------------------------------------------------------------------------------------------------
	PUBLIC error_errno_wrapped
	error_errno_wrapped PROC

		; save rbp and rsp
		push rbp
		mov rbp, rsp

		; allocate registers shadow area
		sub rsp, 4 * 8
		; align rsp to 16 bytes boundary
		and rsp, not 15

		; error_errno();
		call error_errno

		; restore rbp and rsp
		mov rsp, rbp
		pop rbp

		ret

	error_errno_wrapped ENDP
;-------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






