#include "framework.h"
#include "generic.h"
#include "strings.h"
#include "executable.h"
#include "errors.h"
#include "ini.h"
#include "Resource.h"
#include "window.functions.h"
#include "GeoIP.Retriever.h"

static
HWND
MainDialogHandle = null;

static
bool
LoadSettings()
{
	uint32 Count;
	if (!ini_read_uint32(IniFileName, (sueuf *)"IPInfoWebCycle", (sueuf *)"RetrieveCount", &Count)) {
		Count = 15;
	}

	if(!SetDlgItemInt(MainDialogHandle, IDC_IPINFOWEBCYCLE_RETRIEVECOUNT, Count, FALSE)){
		error("LoadSettings() - error in SetDlgItemInt()");
		return false;
	}

	if (!ini_read_uint32(IniFileName, (sueuf*)"IPInfoWebCycle", (sueuf*)"ParseCount", &Count)) {
		Count = 50;
	}

	if (!SetDlgItemInt(MainDialogHandle, IDC_IPINFOWEBCYCLE_PARSECOUNT, Count, FALSE)) {
		error("LoadSettings() - error in SetDlgItemInt()");
		return false;
	}

	return true;
}

static
bool
SaveSettings()
{
	BOOL Translated = FALSE;
	uint32 Count = GetDlgItemInt(
		MainDialogHandle,
		IDC_IPINFOWEBCYCLE_RETRIEVECOUNT,
		&Translated,
		FALSE
	);

	if (Translated) {
		if (!ini_write_uint32(IniFileName, (sueuf*)"IPInfoWebCycle", (sueuf*)"RetrieveCount", Count)) {
			error("LoadSettings() - error in ini_read_uint32()");
			return false;
		}
	}
	else {
		error("LoadSettings() - error in GetDlgItemInt()");
		return false;
	}

	Translated = FALSE;
	Count = GetDlgItemInt(
		MainDialogHandle,
		IDC_IPINFOWEBCYCLE_PARSECOUNT,
		&Translated,
		FALSE
	);

	if (Translated) {
		if (!ini_write_uint32(IniFileName, (sueuf*)"IPInfoWebCycle", (sueuf*)"ParseCount", Count)) {
			error("LoadSettings() - error in ini_read_uint32()");
			return false;
		}
	}
	else {
		error("LoadSettings() - error in GetDlgItemInt()");
		return false;
	}

	return true;
}

INT_PTR
CALLBACK
MainDialogProcedure(HWND hDlg, UINT Message, WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(lParam);

	switch (Message)
	{
		case WM_INITDIALOG:
		{
			MainDialogHandle = hDlg;
			window_set_standard_font(MainDialogHandle);
			LoadSettings();
			return (INT_PTR)TRUE;
		}

		case WM_COMMAND:
		{
			if (LOWORD(wParam) == IDRUN)
			{
				return (INT_PTR)TRUE;
			}
			else if (LOWORD(wParam) == IDCLOSE)
			{
				SendMessage(hDlg, WM_CLOSE, 0, 0);
				return (INT_PTR)TRUE;
			}

			break;
		}

		case WM_CLOSE:
		{
			SaveSettings();
			EndDialog(hDlg, LOWORD(wParam));
			return (INT_PTR)TRUE;
		}
	}

	return (INT_PTR)FALSE;
}
