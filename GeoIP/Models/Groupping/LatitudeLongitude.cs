using System;

namespace GeoIP.Models.Groupping
{
	/* Для группировки по двум float
	*/
	public class LatitudeLongitude
	{
		public float? Latitude { get; set; }
		public float? Longitude { get; set; }
		public Int64 Count { get; set; }
	}
}
