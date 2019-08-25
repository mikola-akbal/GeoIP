INCLUDE errors.inc

; ucrt/time.h: __time64_t __cdecl _time64(__time64_t * _Time);
EXTERN _time64: PROC

_DATA SEGMENT
_DATA ENDS

_TEXT SEGMENT

;--------------------------------------------------------------------------------------------------------------------------------------------------------------
; extern "C" bool seconds_since_unix_epoch(uint64 * seconds);
;--------------------------------------------------------------------------------------------------------------------------------------------------------------
	message_error db "seconds_since_unix_epoch() - error in _time64()", 0

	PUBLIC seconds_since_unix_epoch
	seconds_since_unix_epoch PROC

		; save non-volatile registers
		push r12

				; r12 - assign for seconds
				seconds TEXTEQU <r12>

		; seconds = argument
		mov seconds, rcx

		; argument = null
		xor rcx, rcx
		; rax = _time64(null);
		call _time64

		; if(result == (int64)(-1)) goto error_in_time64
		cmp rax, 0FFFFFFFFFFFFFFFFh
		je error_in_time64

		; *seconds = (uint64)result;
		mov qword ptr [seconds], rax

		; result = true
		mov al, 01h
		jmp exit

	error_in_time64:

		; error_errno();
		call error_errno_wrapped
		; error("message error")
		lea rcx, message_error
		call error_wrapped
		; result = false
		xor al, al

	exit:

		; restore non-volatile registers
		pop r12

		ret

	seconds_since_unix_epoch ENDP
;--------------------------------------------------------------------------------------------------------------------------------------------------------------

_TEXT ENDS

END






