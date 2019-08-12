using GeoIP.Models;
using GeoIP.Models.Query;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Classes.IPv4
{
	public static class Statistics
	{
		private static int GrouppingStringComparison(Models.Groupping.String First, Models.Groupping.String Second)
		{
			if (First.Count > Second.Count)
			{
				return -1;
			}

			if (First.Count < Second.Count)
			{
				return 1;
			}

			if (First.Key == null)
			{
				return 1;
			}

			if (Second.Key == null)
			{
				return -1;
			}

			return 0;
		}

		private static int GrouppingLatitudeLongitudeComparison(Models.Groupping.LatitudeLongitude First, Models.Groupping.LatitudeLongitude Second)
		{
			if (First.Count > Second.Count)
			{
				return -1;
			}

			if (First.Count < Second.Count)
			{
				return 1;
			}

			if (First.Latitude == null || First.Longitude == null)
			{
				return 1;
			}

			if (Second.Latitude == null || Second.Longitude == null)
			{
				return -1;
			}

			return 0;
		}

		private static int GrouppingInt32Comparison(Models.Groupping.Int32 First, Models.Groupping.Int32 Second)
		{
			if (First.Count > Second.Count)
			{
				return -1;
			}

			if (First.Count < Second.Count)
			{
				return 1;
			}

			if (First.Key == null)
			{
				return 1;
			}

			if (Second.Key == null)
			{
				return -1;
			}

			return 0;
		}

		private static int GrouppingInt16Comparison(Models.Groupping.Int16 First, Models.Groupping.Int16 Second)
		{
			if (First.Count > Second.Count)
			{
				return -1;
			}

			if (First.Count < Second.Count)
			{
				return 1;
			}

			if (First.Key == null)
			{
				return 1;
			}

			if (Second.Key == null)
			{
				return -1;
			}

			return 0;
		}

		private static int GrouppingSourceComparison(Models.Groupping.Source First, Models.Groupping.Source Second)
		{
			if (First.Count > Second.Count)
			{
				return -1;
			}

			if (First.Count < Second.Count)
			{
				return 1;
			}

			return 0;
		}







		public class GrouppingModel
		{
			public UInt64 RecordsCount { get; set; }

			public List<Models.Groupping.Source> SourceList { get; set; }
			public List<Models.Groupping.Int32> ASNList { get; set; }
			public List<Models.Groupping.Int16> ISPIdList { get; set; }
			public List<Models.Groupping.Int16> ContinentCodeIdList { get; set; }
			public List<Models.Groupping.Int16> ContinentNameIdList { get; set; }
			public List<Models.Groupping.Int16> CountryCodeIdList { get; set; }
			public List<Models.Groupping.Int16> CountryNameIdList { get; set; }
			public List<Models.Groupping.Int16> RegionCodeIdList { get; set; }
			public List<Models.Groupping.Int16> RegionNameIdList { get; set; }
			public List<Models.Groupping.Int16> CityIdList { get; set; }
			public List<Models.Groupping.Int16> PostalCodeIdList { get; set; }
			public List<Models.Groupping.Int16> TimeZoneIdList { get; set; }
			public List<Models.Groupping.LatitudeLongitude> LatitudeLongitudeList { get; set; }
			public List<Models.Groupping.String> DomainList { get; set; }
		}






		/* Выбор непосредственно из таблицы, действительно очень долгий.
		 * Быстрее выбрать во временную таблицу, и делать группировки уже по ней.
		 * Индексы по временной таблице, похоже, не нужны - с ними время несколько больше.
		*/
		public static async Task<GrouppingModel> Groupping(IEnumerable<Models.IPv4.NetBlock> NetBlocks)
		{
			GrouppingModel GrouppingModel = new GrouppingModel();

			string TempTableName = "TempTable" + Guid.NewGuid().ToString().Replace("-", "");

			try
			{
				/* Выбираем адреса, принадлежащие указанным нетблокам во временную таблицу */

				// Transact-SQL
				string Query = $"SELECT * INTO {TempTableName} FROM IPv4Informations WHERE (1 = 0)";

				foreach (var NetBlock in NetBlocks)
				{
					Query += $" OR (Address >= {(Int32)NetBlock.LessAddress()} AND Address <= {(Int32)NetBlock.GreaterAddress()})";
				}

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					await dbContext.Database.ExecuteSqlCommandAsync(Query);
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}








				/* Индексы не нужны - их создание даёт дополнительную временную задержку,
				 * а не ускоряет группировки по временной таблице
				 * По крайней мере, на 200 тысячах записей это так.
				 * Без индексов время 1:05, с индексами - 1:13.
				*/







				/* Количество строк */

				// Transact-SQL
				Query = $"SELECT COUNT_BIG(*) AS Count FROM {TempTableName}";

				CountBig CountBig;
				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.RecordsCount = (UInt64)CountBig.Count;








				/* Source */

				// Transact-SQL
				Query = $"SELECT Source AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY Source";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.SourceList = await dbContext.GrouppingSource.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.SourceList.Sort(GrouppingSourceComparison);








				/* ASN */

				// Transact-SQL
				Query = $"SELECT ASN AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY ASN";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.ASNList = await dbContext.GrouppingInt32.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.ASNList.Sort(GrouppingInt32Comparison);







				/* ISPId */

				// Transact-SQL
				Query = $"SELECT ISPId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY ISPId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.ISPIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.ISPIdList.Sort(GrouppingInt16Comparison);







				/* ContinentCodeId */

				// Transact-SQL
				Query = $"SELECT ContinentCodeId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY ContinentCodeId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.ContinentCodeIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.ContinentCodeIdList.Sort(GrouppingInt16Comparison);







				/* ContinentNameId */

				// Transact-SQL
				Query = $"SELECT ContinentNameId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY ContinentNameId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.ContinentNameIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.ContinentNameIdList.Sort(GrouppingInt16Comparison);







				/* CountryCodeId */

				// Transact-SQL
				Query = $"SELECT CountryCodeId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY CountryCodeId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.CountryCodeIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.CountryCodeIdList.Sort(GrouppingInt16Comparison);







				/* CountryNameId */

				// Transact-SQL
				Query = $"SELECT CountryNameId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY CountryNameId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.CountryNameIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.CountryNameIdList.Sort(GrouppingInt16Comparison);







				/* RegionCodeId */

				// Transact-SQL
				Query = $"SELECT RegionCodeId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY RegionCodeId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.RegionCodeIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.RegionCodeIdList.Sort(GrouppingInt16Comparison);







				/* RegionNameId */

				// Transact-SQL
				Query = $"SELECT RegionNameId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY RegionNameId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.RegionNameIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.RegionNameIdList.Sort(GrouppingInt16Comparison);







				/* CityId */

				// Transact-SQL
				Query = $"SELECT CityId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY CityId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.CityIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.CityIdList.Sort(GrouppingInt16Comparison);







				/* PostalCodeId */

				// Transact-SQL
				Query = $"SELECT PostalCodeId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY PostalCodeId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.PostalCodeIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.PostalCodeIdList.Sort(GrouppingInt16Comparison);








				/* TimeZoneId */

				// Transact-SQL
				Query = $"SELECT TimeZoneId AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY TimeZoneId";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.TimeZoneIdList = await dbContext.GrouppingInt16.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.TimeZoneIdList.Sort(GrouppingInt16Comparison);







				/* Domain */

				// Transact-SQL
				Query = $"SELECT Domain AS 'Key', COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY Domain";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.DomainList = await dbContext.GrouppingString.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.DomainList.Sort(GrouppingStringComparison);








				/* Latitude, Longitude */

				// Transact-SQL
				Query = $"SELECT Latitude, Longitude, COUNT_BIG(*) AS Count FROM {TempTableName} GROUP BY Latitude, Longitude";

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					GrouppingModel.LatitudeLongitudeList = await dbContext.GrouppingLatitudeLongitude.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}

				GrouppingModel.LatitudeLongitudeList.Sort(GrouppingLatitudeLongitudeComparison);
			}
			finally
			{
				// Что бы ни было, удаляем временную таблицу
				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
					string DropStatement = $"DROP TABLE IF EXISTS {TempTableName}";
					await dbContext.Database.ExecuteSqlCommandAsync(DropStatement);
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
				}
			}

			return GrouppingModel;
		}

		public static async Task<GrouppingModel> Groupping(Models.IPv4.NetBlock NetBlock)
		{
			var List = new List<Models.IPv4.NetBlock>();
			List.Add(NetBlock);
			return await Groupping(List);
		}
	}
}
