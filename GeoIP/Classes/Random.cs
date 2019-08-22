using System;
using System.Runtime.InteropServices;

namespace GeoIP.Classes
{
	public static class Random
	{
		[DllImport("D:\\Projects\\NativeRandom\\NativeRandom\\Release\\NativeRandom.dll")]
		private static extern UInt64 NextUInt64();

		public static double NextDouble()
		{
			return ((double)NextUInt64() / (double)18446744073709551615);
		}
	}
}
