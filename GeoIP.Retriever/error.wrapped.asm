; extern "C" proc error(const char * message);
EXTERN error: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;-------------------------------------------------------------------------------------------------------------------------------
; extern "C" proc error_wrapped(const char * message);
;-------------------------------------------------------------------------------------------------------------------------------
	PUBLIC error_wrapped
	error_wrapped PROC

		; save rbp and rsp
		push rbp
		mov rbp, rsp

		; allocate registers shadow area
		sub rsp, 4 * 8
		; align rsp to 16 bytes boundary
		and rsp, not 15

		; error(message);
		call error

		; restore rbp and rsp
		mov rsp, rbp
		pop rbp

		ret

	error_wrapped ENDP
;-------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






