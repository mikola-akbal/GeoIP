#include "framework.h"
#include "GeoIP.Retriever.h"

#include "crt.h"
#include "cpuid.h"
#include "random.h"
#include "errors.h"
#include "executable.h"
#include "window.functions.h"
#include "sockets.h"
#include "strings.h"

#include "MainDialog.h"

HINSTANCE Instance;

wchar_t
IniFileName[IniFileNameBufferLength];

bool
GetIniFileName()
{
	IniFileName[0] = 0;

	if (!wchar_t_append(IniFileName, IniFileNameBufferLength, Executable->Folder)) {
		error("GetIniFileName() - error in wchar_t_append");
		return false;
	}

	if (!wchar_t_append(IniFileName, IniFileNameBufferLength, Executable->NameWithoutExtension)) {
		error("GetIniFileName() - error in wchar_t_append");
		return false;
	}

	if (!wchar_t_append(IniFileName, IniFileNameBufferLength, L".ini")) {
		error("GetIniFileName() - error in wchar_t_append");
		return false;
	}

	return true;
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

	crt_initialize();
	cpuid_initialize();
	random_initialize();

	errors_initialize();
	if (!ExecutableInitialize()) return 0;

	windows_initialize();
	if (!sockets_initialize()) return 0;

	if (!GetIniFileName()) {
		error("wWinMain() - error in GetIniFileName()");
		return 0;
	}

	Instance = hInstance;

	DialogBox(Instance, MAKEINTRESOURCE(IDD_MAINDIALOG), NULL, MainDialogProcedure);

	return 0;
}
