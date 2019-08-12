using System;

namespace GeoIP.Models.Groupping
{
	/* Для группировки по Source
	*/
	public class Source
	{
		public Classes.Source Key { get; set; }
		public Int64 Count { get; set; }
	}
}
