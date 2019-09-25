using System.Runtime.InteropServices;

namespace GeoIP.Classes
{
	public static class Random
	{
		private static class NativeDll
		{
			[DllImport("D:\\Projects\\Native\\Release.x64\\Native.dll")]
			public static extern double RandomDouble();
		}

		public static double Double()
		{
			return NativeDll.RandomDouble();
		}
	}
}
