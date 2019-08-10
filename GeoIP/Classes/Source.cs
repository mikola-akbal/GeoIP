using System;

namespace GeoIP.Classes
{
	/* Источник сведений
	 * Уже введённые значения не изменяй:
	 * числовые значения - в базе
	*/
	public enum Source : Byte
	{
		KeyCDN = 2,
		IPInfo = 4,
		IPStack = 7
	}
}
