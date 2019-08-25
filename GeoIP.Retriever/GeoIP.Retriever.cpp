// GeoIP.Retriever.cpp : Определяет точку входа для приложения.
//

#include "framework.h"
#include "GeoIP.Retriever.h"

HINSTANCE Instance;

INT_PTR
CALLBACK
MainDialogProcedure(HWND hDlg, UINT Message, WPARAM wParam, LPARAM lParam)
{
	UNREFERENCED_PARAMETER(lParam);

	switch (Message)
	{
		case WM_INITDIALOG:
		{
			return (INT_PTR)TRUE;
		}

		case WM_COMMAND:
		{
			if (LOWORD(wParam) == IDOK || LOWORD(wParam) == IDCANCEL)
			{
				EndDialog(hDlg, LOWORD(wParam));
				return (INT_PTR)TRUE;
			}
			break;
		}
	}

	return (INT_PTR)FALSE;
}

int
APIENTRY
wWinMain(_In_ HINSTANCE hInstance,
		_In_opt_ HINSTANCE hPrevInstance,
		_In_ LPWSTR	lpCmdLine,
		_In_ int nCmdShow)
{
	UNREFERENCED_PARAMETER(hPrevInstance);
	UNREFERENCED_PARAMETER(lpCmdLine);

	Instance = hInstance;

	DialogBox(Instance, MAKEINTRESOURCE(IDD_MAINDIALOG), NULL, MainDialogProcedure);

	return 0;
}
