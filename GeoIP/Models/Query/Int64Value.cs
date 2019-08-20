using System;

namespace GeoIP.Models.Query
{
	/* Для выборки из базы значений с SQL-типом BIGINT,
	 * в частности, Id
	*/
	public class Int64Value
	{
		public Int64 Value { get; set; }
	}
}
