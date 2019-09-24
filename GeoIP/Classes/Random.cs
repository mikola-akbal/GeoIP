using System.Runtime.InteropServices;

namespace GeoIP.Classes
{
	public static class Random
	{
		[DllImport("D:\\Projects\\Native\\Release.x64\\Native.dll")]
		private static extern double RandomDouble();

		public static double Double()
		{
			return RandomDouble();
		}
	}
}
