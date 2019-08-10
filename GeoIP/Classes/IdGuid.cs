using System;

namespace GeoIP.Classes
{
	public static class IdGuid
	{
		public static string New()
		{
			return "Id-" + Guid.NewGuid().ToString();
		}
	}
}
