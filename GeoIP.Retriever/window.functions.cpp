#include "framework.h"

#include "generic.h"
#include "errors.h"
#include "window.functions.h"



static
bool
initialized = false;

static
HFONT
standard_font = null;

#pragma comment(lib, "comctl32.lib")

proc
windows_initialize(){
	if(initialized) return;

	INITCOMMONCONTROLSEX structure;
	structure.dwSize = sizeof(INITCOMMONCONTROLSEX);
	structure.dwICC = ICC_PROGRESS_CLASS;

	if(!InitCommonControlsEx(&structure)){
		error_last();
		error("windows_initialize() - error in InitCommonControlsEx()");
	}

	standard_font = CreateFontW(0, 0, 0, 0, FW_BOLD, FALSE, FALSE, FALSE, DEFAULT_CHARSET, OUT_DEFAULT_PRECIS, CLIP_DEFAULT_PRECIS, DEFAULT_QUALITY, DEFAULT_PITCH, L"Courier New");
	if(!standard_font){
		error_last();
		error("windows_initialize() - error in CreateFontW()");
	}

	initialized = true;
}

proc
windows_release(){
	if(!initialized) return;

	if(standard_font){
		if(!DeleteObject(standard_font)){
			error_last();
			error("windows_release() - error in DeleteObject()");
		}

		standard_font = null;
	}

	initialized = false;
}

bool
window_set_position(HWND window, const uint32 x, const uint32 y){
	if(!SetWindowPos(window, HWND(0), x, y, 0, 0, SWP_NOOWNERZORDER | SWP_NOSIZE)){
		error_last();
		error("set_window_position() - error in SetWindowPos()");
		return false;
	}

	return true;
}

bool
window_set_size(HWND window, const uint32 width, const uint32 height){
	if(!SetWindowPos(window, HWND(0), 0, 0, width, height, SWP_NOOWNERZORDER | SWP_NOMOVE)){
		error_last();
		error("set_window_size() - error in SetWindowPos()");
		return false;
	}

	return true;
}

bool
window_set_position_and_size(HWND window, const uint32 x, const uint32 y, const uint32 width, const uint32 height){
	if(!SetWindowPos(window, HWND(0), x, y, width, height, SWP_NOOWNERZORDER)){
		error_last();
		error("set_window_position_and_size() - error in SetWindowPos()");
		return false;
	}

	return true;
}

bool
get_screen_rectangle(RECT * rectangle){
	HWND screen = GetDesktopWindow();
	if(!screen){
		error_last();
		error("get_screen_rectangle() - error in GetDesktopWindow()");
		return false;
	}

	if(!GetWindowRect(screen, rectangle)){
		error_last();
		error("get_screen_rectangle() - error in GetWindowRect()");
		return false;
	}

	return true;
}

bool
get_client_rectangle(const HWND window, RECT * rectangle){
	if(!GetClientRect(window, rectangle)){
		error_last();
		error("get_client_rectangle() - error in GetClientRect()");
		return false;
	}

	return true;
}

bool
get_window_rectangle(const HWND window, RECT * rectangle){
	if(!GetWindowRect(window, rectangle)){
		error_last();
		error("get_window_rectangle() - error in GetWindowRect()");
		return false;
	}

	return true;
}

bool
get_window_normal_placement(const HWND window, RECT * rectangle){
	WINDOWPLACEMENT structure;
	structure.length = sizeof(WINDOWPLACEMENT);

	if(!GetWindowPlacement(window, &structure)){
		error_last();
		error("get_window_normal_placement() - error in GetWindowPlacement()");
		return false;
	}

	rectangle->top = structure.rcNormalPosition.top;
	rectangle->bottom = structure.rcNormalPosition.bottom;
	rectangle->left = structure.rcNormalPosition.left;
	rectangle->right = structure.rcNormalPosition.right;

	return true;
}

bool
window_screen_center(HWND window){
	RECT screen_rectangle;
	if(!get_screen_rectangle(&screen_rectangle)) return false;

	RECT window_rectangle;
	if(!get_window_rectangle(window, &window_rectangle)) return false;

	uint32 x = (screen_rectangle.right - screen_rectangle.left) / 2 - (window_rectangle.right - window_rectangle.left) / 2;
	uint32 y = (screen_rectangle.bottom - screen_rectangle.top) / 2 - (window_rectangle.bottom - window_rectangle.top) / 2;

	if(!window_set_position(window, x, y)) return false;

	return true;
}

HWND
create_static(HINSTANCE instance_handle, const HWND parent, const wchar_t * text){
	HWND result = CreateWindow(L"STATIC", text, WS_CHILD, 0, 0, 0, 0, parent, nullptr, instance_handle, nullptr);
	if(!result){
		error_last();
		error("create_static() - error in CreateWindow()");
		return null;
	}

	return result;
}

HWND
create_button(HINSTANCE instance_handle, const HWND parent, const wchar_t * text, const uint16 id){
	HWND result = CreateWindow(L"BUTTON", text, WS_CHILD | BS_FLAT, 0, 0, 0, 0, parent, (HMENU)id, instance_handle, nullptr);
	if(!result){
		error_last();
		error("create_button() - error in CreateWindow()");
		return null;
	}

	return result;
}

HWND
create_progress(HINSTANCE instance_handle, const HWND parent){
	HWND result = CreateWindow(PROGRESS_CLASS, L"", WS_CHILD, 0, 0, 0, 0, parent, nullptr, instance_handle, nullptr);
	if(!result){
		error_last();
		error("create_progress() - error in CreateWindow()");
		return null;
	}

	return result;
}

HWND
create_window(HINSTANCE instance_handle, const wchar_t * class_name, const wchar_t * text, uint32 style){
	HWND result = CreateWindow(class_name, text, style, 0, 0, 0, 0, nullptr, nullptr, instance_handle, nullptr);
	if(!result){
		error_last();
		error("create_window() - error in CreateWindow()");
		return null;
	}

	return result;
}

static
BOOL
CALLBACK
set_standard_font(HWND child, LPARAM lParam){
	if(standard_font){
		SendMessageW(child, WM_SETFONT, (WPARAM)standard_font, TRUE);
	}

	return TRUE;
}

bool
window_set_standard_font(HWND window){
	if(!EnumChildWindows(window, set_standard_font, 0)){
		/* There are no child windows */
		if(GetLastError() == 0) return true;

		error_last();
		error("window_set_standard_font() - error in EnumChildWindows()");
		return false;
	}

	return true;
}

bool
window_show(HWND window, int show){
	ShowWindow(window, show);

	if(!UpdateWindow(window)){
		error_last();
		error("window_show() - error in UpdateWindow()");
		return false;
	}

	return true;
}

bool
window_close(HWND window){
	LRESULT result = SendMessageW(window, WM_CLOSE, 0, 0);
	if(!result) return true;
	return false;
}

bool
combo_box_clear(HWND combo_box){
	SendMessageW(combo_box, CB_RESETCONTENT, 0, 0);
	return true;
}

bool
combo_box_add(HWND combo_box, const wchar_t * string, const uint32 value){
	LRESULT index = SendMessageW(combo_box, CB_ADDSTRING, 0, (LPARAM)string);
	if(index == CB_ERR){
		error("combo_box_add() - error in SendMessageW(CB_ADDSTRING)");
		return false;
	}

	LRESULT result = SendMessageW(combo_box, CB_SETITEMDATA, (WPARAM)index, (LPARAM)value);
	if(result == CB_ERR){
		error("combo_box_add() - error in SendMessageW(CB_SETITEMDATA)");
		return false;
	}

	return true;
}

bool
combo_box_count(HWND combo_box, uint32 * count){
	LRESULT result = SendMessageW(combo_box, CB_GETCOUNT, 0, 0);
	if(result == CB_ERR){
		error("combo_box_count() - error in SendMessageW(CB_GETCOUNT)");
		return false;
	}

	*count = (uint32)result;
	return true;
}

static
bool
combo_box_get_value(HWND combo_box, const uint32 index, uint32 * value){
	LRESULT result = SendMessageW(combo_box, CB_GETITEMDATA, (WPARAM)index, 0);
	if(result == CB_ERR){
		error("combo_box_get_value() - error in SendMessageW(CB_GETITEMDATA)");
		return false;
	}

	*value = (uint32)result;
	return true;
}

bool
combo_box_get_current_value(HWND combo_box, uint32 * value){
	int32 index = combo_box_get_current_index(combo_box);
	if(index < 0) return false;

	if(!combo_box_get_value(combo_box, index, value)) { error("combo_box_get_current_value() - error in combo_box_get_value()"); return false; }

	return true;
}

bool
combo_box_set_current_value(HWND combo_box, const uint32 value){
	uint32 count;
	if(!combo_box_count(combo_box, &count)) { error("combo_box_set_current_value() - error in combo_box_count()"); return false; }

	for(uint32 index = 0; index < count; index++){
		uint32 current_value;
		if(!combo_box_get_value(combo_box, index, &current_value)) { error("combo_box_set_current_value() - error in combo_box_get_value()"); return false; }

		if(current_value == value){
			if(!combo_box_set_current_index(combo_box, index)) { error("combo_box_set_current_value() - error in combo_box_set_current_index()"); return false; }
			break;
		}
	}

	return true;
}

bool
combo_box_get_current_string(HWND combo_box, wchar_t * string, const uint string_buffer_length){
	int32 index = combo_box_get_current_index(combo_box);
	if(index < 0) return false;

	LRESULT result = SendMessageW(combo_box, CB_GETLBTEXTLEN, (WPARAM)index, 0);
	if(result == CB_ERR){
		error("combo_box_get_current_string() - error in SendMessageW(CB_GETLBTEXTLEN)");
		return false;
	}

	if(string_buffer_length < (uint)(result + 1)){
		error("combo_box_get_current_string() - string buffer is not enough");
		return false;
	}

	result = SendMessageW(combo_box, CB_GETLBTEXT, (WPARAM)index, (LPARAM)string);
	if(result == CB_ERR){
		error("combo_box_get_current_string() - error in SendMessageW(CB_GETLBTEXT)");
		return false;
	}

	string[string_buffer_length - 1] = 0;

	return true;
}

bool
combo_box_set_current_string(HWND combo_box, const wchar_t * string){
	LRESULT index = SendMessageW(combo_box, CB_FINDSTRINGEXACT, (WPARAM)(-1), (LPARAM)string);
	if(index == CB_ERR){
		error(L"combo_box_set_current_string() - error in SendMessageW(CB_FINDSTRINGEXACT) - can not find specified string. string = \"", string, L"\"");
		return false;
	}

	if(!combo_box_set_current_index(combo_box, (int32)index)) { error("combo_box_set_current_string() - error in combo_box_set_current_index()"); return false; }

	return true;
}

int32
combo_box_get_current_index(HWND combo_box){
	return (int32)SendMessageW(combo_box, CB_GETCURSEL, 0, 0);
}

bool
combo_box_set_current_index(HWND combo_box, const int32 index){
	LRESULT result = SendMessageW(combo_box, CB_SETCURSEL, (WPARAM)index, 0);
	if(result == CB_ERR){
		error("combo_box_set_current_index() - error in SendMessageW(CB_SETCURSEL)");
		return false;
	}

	return true;
}

bool
combo_box_remove_value(HWND combo_box, const uint32 value){
	uint32 count;
	if(!combo_box_count(combo_box, &count)) { error("combo_box_remove_value() - error in combo_box_count()"); return false; }

	for(uint32 index = 0; index < count; index++){
		uint32 current_value;
		if(!combo_box_get_value(combo_box, index, &current_value)) { error("combo_box_remove_value() - error in combo_box_get_value()"); return false; }

		if(current_value == value){
			LRESULT result = SendMessageW(combo_box, CB_DELETESTRING, (WPARAM)index, 0);
			if(result == CB_ERR){
				error("combo_box_remove_value() - error in SendMessageW(CB_DELETESTRING)");
				return false;
			}

			break;
		}
	}

	return true;
}

bool
list_box_clear(HWND list_box){
	SendMessageW(list_box, LB_RESETCONTENT, 0, 0);
	return true;
}

bool
list_box_add(HWND list_box, const wchar_t * string, const uint32 value){
	LRESULT index = SendMessageW(list_box, LB_ADDSTRING, 0, (LPARAM)string);
	if(index == LB_ERR || index == LB_ERRSPACE){
		error("list_box_add() - error in SendMessageW(LB_ADDSTRING)");
		return false;
	}

	LRESULT result = SendMessageW(list_box, LB_SETITEMDATA, (WPARAM)index, (LPARAM)value);
	if(result == LB_ERR){
		error("list_box_add() - error in SendMessageW(LB_SETITEMDATA)");
		return false;
	}

	return true;
}

bool
list_box_remove_index(HWND list_box, const uint32 index){
	LRESULT result = SendMessageW(list_box, LB_DELETESTRING, (WPARAM)index, 0);
	if(result == LB_ERR){
		error("list_box_remove_index() - error in SendMessageW(LB_DELETESTRING)");
		return false;
	}

	return true;
}

int32
list_box_get_current_index(HWND list_box){
	return (int32)SendMessageW(list_box, LB_GETCURSEL, 0, 0);
}

bool
list_box_set_current_index(HWND list_box, const int32 index){
	LRESULT result = SendMessageW(list_box, LB_SETCURSEL, (WPARAM)index, 0);
	if(result == LB_ERR){
		error("list_box_set_current_index() - error in SendMessageW(LB_SETCURSEL)");
		return false;
	}

	return true;
}

static
bool
list_box_get_value(HWND list_box, const uint32 index, uint32 * value){
	LRESULT result = SendMessageW(list_box, LB_GETITEMDATA, (WPARAM)index, 0);
	if(result == LB_ERR){
		error("list_box_get_value() - error in SendMessageW(LB_GETITEMDATA)");
		return false;
	}

	*value = (uint32)result;
	return true;
}

bool
list_box_get_current_value(HWND list_box, uint32 * value){
	int32 index = list_box_get_current_index(list_box);
	if(index < 0) return false;

	if(!list_box_get_value(list_box, index, value)) { error("list_box_get_current_value() - error in list_box_get_value()"); return false; }

	return true;
}

bool
list_box_get_current_string(HWND list_box, wchar_t * string, const uint string_buffer_length){
	int32 index = list_box_get_current_index(list_box);
	if(index < 0) return false;

	LRESULT result = SendMessageW(list_box, LB_GETTEXTLEN, (WPARAM)index, 0);
	if(result == LB_ERR){
		error("list_box_get_current_string() - error in SendMessageW(LB_GETTEXTLEN)");
		return false;
	}

	if(string_buffer_length < (uint)(result + 1)){
		error("list_box_get_current_string() - string buffer is not enough");
		return false;
	}

	result = SendMessageW(list_box, LB_GETTEXT, (WPARAM)index, (LPARAM)string);
	if(result == LB_ERR){
		error("list_box_get_current_string() - error in SendMessageW(LB_GETTEXT)");
		return false;
	}

	string[string_buffer_length - 1] = 0;

	return true;
}

bool
list_box_count(HWND list_box, uint32 * count){
	LRESULT result = SendMessageW(list_box, LB_GETCOUNT, 0, 0);
	if(result == LB_ERR){
		error("list_box_count() - error in SendMessageW(LB_GETCOUNT)");
		return false;
	}

	*count = (uint32)result;
	return true;
}

bool
window_get_text(HWND window, wchar_t * buffer, const uint buffer_length){
	if(buffer_length == 0) return false;

	LRESULT result = SendMessageW(window, WM_GETTEXT, (WPARAM)buffer_length, (LPARAM)buffer);
	if(result < 0){
		error("window_get_text() - error in SendMessageW(WM_GETTEXT)");
		return false;
	}

	buffer[buffer_length - 1] = 0;

	return true;
}

bool
window_set_text(HWND window, const wchar_t * string){
	LRESULT result = SendMessageW(window, WM_SETTEXT, 0, (LPARAM)string);
	if(result == TRUE) return true;

	error("window_set_text() - error in SendMessageW(WM_SETTEXT)");
	return false;
}

proc
window_enable(HWND window, const bool state){
	EnableWindow(window, state);
}

proc
edit_set_text_limit(HWND edit, const uint32 limit){
	SendMessageW(edit, EM_SETLIMITTEXT, (WPARAM)limit, 0);
}
