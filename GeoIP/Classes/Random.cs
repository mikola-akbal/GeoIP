using System;

namespace GeoIP.Classes
{
	public static class Random
	{
		private static object LockObject = new object();
		private static System.Random Generator = new System.Random((int)DateTime.UtcNow.Ticks);

		public static double NextDouble()
		{
			double Result;

			lock (LockObject)
			{
				Result = Generator.NextDouble();
			}

			return Result;
		}
	}
}
