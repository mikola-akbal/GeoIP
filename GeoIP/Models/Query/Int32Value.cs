using System;

namespace GeoIP.Models.Query
{
	/* Для выборки из базы значений с SQL-типом INT,
	 * в частности, адресов IPv4
	*/
	public class Int32Value
	{
		public Int32 Value { get; set; }
	}
}
