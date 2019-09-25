using System;
using System.Runtime.InteropServices;

namespace GeoIP.Classes
{
	public static class TimeStampCounter
	{
		private static class NativeDll
		{
			[DllImport("D:\\Projects\\Native\\Release.x64\\Native.dll")]
			public static extern UInt64 TimeStampCounter();
		}

		public static UInt64 Get()
		{
			return NativeDll.TimeStampCounter();
		}
	}
}
