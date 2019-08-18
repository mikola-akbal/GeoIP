using System;
using GeoIP.Classes;
using GeoIP.Models.Query;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using GeoIP.Models.Compression;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Web;

namespace GeoIP.Models.IPv4
{
	public class Information
	{
		public Int64 Id { get; set; }

		/* Адрес
		 * Intel Byte Order
		*/
		public UInt32 Address { get; set; }

		/* Источник данных
		 * Одно из значений перечисления Source
		*/
		public Source Source { get; set; }

		/* Время получения сведений
		*/
		public DateTime RetrieveTime { get; set; }






		/* ASN - Autonomous System Number
		 * 32-битное число, идентификатор автономной системы
		 * nullable - информация может отсуцтвовать
		*/
		public UInt32? ASN { get; set; }





		/* Internet Service Provider
		*/
		public Int16? ISPId { get; set; }
		[ForeignKey("ISPId")]
		public ISP ISP { get; set; }





		public Int16? ContinentCodeId { get; set; }
		[ForeignKey("ContinentCodeId")]
		public ContinentCode ContinentCode { get; set; }





		public Int16? ContinentNameId { get; set; }
		[ForeignKey("ContinentNameId")]
		public ContinentName ContinentName { get; set; }





		public Int16? CountryCodeId { get; set; }
		[ForeignKey("CountryCodeId")]
		public CountryCode CountryCode { get; set; }





		public Int16? CountryNameId { get; set; }
		[ForeignKey("CountryNameId")]
		public CountryName CountryName { get; set; }





		public Int16? RegionCodeId { get; set; }
		[ForeignKey("RegionCodeId")]
		public RegionCode RegionCode { get; set; }




		public Int16? RegionNameId { get; set; }
		[ForeignKey("RegionNameId")]
		public RegionName RegionName { get; set; }




		public Int16? CityId { get; set; }
		[ForeignKey("CityId")]
		public City City { get; set; }




		public Int16? PostalCodeId { get; set; }
		[ForeignKey("PostalCodeId")]
		public PostalCode PostalCode { get; set; }




		public Int16? TimeZoneId { get; set; }
		[ForeignKey("TimeZoneId")]
		public Compression.TimeZone TimeZone { get; set; }




		/* Достаточно точности float
		 * nullable - сведений может не быть
		 * 
		 * По умолчанию используецца SQL тип REAL:
		 * real - 3.40E + 38 to -1.18E - 38, 0 and 1.18E - 38 to 3.40E + 38 - 4 Bytes
		 * т.е. то, что нам нужно
		*/
		public float? Latitude { get; set; }
		public float? Longitude { get; set; }




		/* Повторений по этому столбцу нет - сжатие не требуецца
		 * Группировки по этому столбцу нет смысла делать
		*/
		public string Domain { get; set; }



















		[NotMapped]
		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		public async Task SetISPAsync(ApplicationDbContext dbContext, string ISPValue)
		{
			if (ISPValue == null)
			{
				ISP = null;
				return;
			}

			ISPValue = ISPValue.Trim(TrimCharacters);
			ISPValue = HttpUtility.HtmlDecode(ISPValue);

			if (ISPValue.Length == 0)
			{
				ISP = null;
				return;
			}

			var ISPEntry = await
				(from isp in dbContext.ISPs
				 where isp.Value == ISPValue
				 select isp)
				.FirstOrDefaultAsync();

			if (ISPEntry == null)
			{
				ISPEntry = new ISP();
				ISPEntry.Value = ISPValue;

				dbContext.Entry(ISPEntry).State = EntityState.Added;
			}

			ISP = ISPEntry;

			/* Здесь сохранение не делаем - это делает вызывающий код
			 * Если сделать здесь, то избыточность - сохранение делаецца и так вызывающим кодом.
			 * 
			 * Все объекты принадлежат одному контексту и сохраняюцца одним вызовом
			*/
		}

		public async Task SetContinentCodeAsync(ApplicationDbContext dbContext, string ContinentCodeValue)
		{
			if (ContinentCodeValue == null)
			{
				ContinentCode = null;
				return;
			}

			ContinentCodeValue = ContinentCodeValue.Trim(TrimCharacters);
			ContinentCodeValue = HttpUtility.HtmlDecode(ContinentCodeValue);

			if (ContinentCodeValue.Length == 0)
			{
				ContinentCode = null;
				return;
			}

			var ContinentCodeEntry = await
				(from continentcode in dbContext.ContinentCodes
				 where continentcode.Value == ContinentCodeValue
				 select continentcode)
				.FirstOrDefaultAsync();

			if (ContinentCodeEntry == null)
			{
				ContinentCodeEntry = new ContinentCode();
				ContinentCodeEntry.Value = ContinentCodeValue;

				dbContext.Entry(ContinentCodeEntry).State = EntityState.Added;
			}

			ContinentCode = ContinentCodeEntry;
		}

		public async Task SetContinentNameAsync(ApplicationDbContext dbContext, string ContinentNameValue)
		{
			if (ContinentNameValue == null)
			{
				ContinentName = null;
				return;
			}

			ContinentNameValue = ContinentNameValue.Trim(TrimCharacters);
			ContinentNameValue = HttpUtility.HtmlDecode(ContinentNameValue);

			if (ContinentNameValue.Length == 0)
			{
				ContinentName = null;
				return;
			}

			var ContinentNameEntry = await
				(from continentname in dbContext.ContinentNames
				 where continentname.Value == ContinentNameValue
				 select continentname)
				.FirstOrDefaultAsync();

			if (ContinentNameEntry == null)
			{
				ContinentNameEntry = new ContinentName();
				ContinentNameEntry.Value = ContinentNameValue;

				dbContext.Entry(ContinentNameEntry).State = EntityState.Added;
			}

			ContinentName = ContinentNameEntry;
		}

		public async Task SetCountryCodeAsync(ApplicationDbContext dbContext, string CountryCodeValue)
		{
			if (CountryCodeValue == null)
			{
				CountryCode = null;
				return;
			}

			CountryCodeValue = CountryCodeValue.Trim(TrimCharacters);
			CountryCodeValue = HttpUtility.HtmlDecode(CountryCodeValue);

			if (CountryCodeValue.Length == 0)
			{
				CountryCode = null;
				return;
			}

			var CountryCodeEntry = await
				(from countrycode in dbContext.CountryCodes
				 where countrycode.Value == CountryCodeValue
				 select countrycode)
				.FirstOrDefaultAsync();

			if (CountryCodeEntry == null)
			{
				CountryCodeEntry = new CountryCode();
				CountryCodeEntry.Value = CountryCodeValue;

				dbContext.Entry(CountryCodeEntry).State = EntityState.Added;
			}

			CountryCode = CountryCodeEntry;
		}

		public async Task SetCountryNameAsync(ApplicationDbContext dbContext, string CountryNameValue)
		{
			if (CountryNameValue == null)
			{
				CountryName = null;
				return;
			}

			CountryNameValue = CountryNameValue.Trim(TrimCharacters);
			CountryNameValue = HttpUtility.HtmlDecode(CountryNameValue);

			if (CountryNameValue.Length == 0)
			{
				CountryName = null;
				return;
			}

			var CountryNameEntry = await
				(from countryname in dbContext.CountryNames
				 where countryname.Value == CountryNameValue
				 select countryname)
				.FirstOrDefaultAsync();

			if (CountryNameEntry == null)
			{
				CountryNameEntry = new CountryName();
				CountryNameEntry.Value = CountryNameValue;

				dbContext.Entry(CountryNameEntry).State = EntityState.Added;
			}

			CountryName = CountryNameEntry;
		}

		public async Task SetRegionCodeAsync(ApplicationDbContext dbContext, string RegionCodeValue)
		{
			if (RegionCodeValue == null)
			{
				RegionCode = null;
				return;
			}

			RegionCodeValue = RegionCodeValue.Trim(TrimCharacters);
			RegionCodeValue = HttpUtility.HtmlDecode(RegionCodeValue);

			if (RegionCodeValue.Length == 0)
			{
				RegionCode = null;
				return;
			}

			var RegionCodeEntry = await
				(from regioncode in dbContext.RegionCodes
				 where regioncode.Value == RegionCodeValue
				 select regioncode)
				.FirstOrDefaultAsync();

			if (RegionCodeEntry == null)
			{
				RegionCodeEntry = new RegionCode();
				RegionCodeEntry.Value = RegionCodeValue;

				dbContext.Entry(RegionCodeEntry).State = EntityState.Added;
			}

			RegionCode = RegionCodeEntry;
		}

		public async Task SetRegionNameAsync(ApplicationDbContext dbContext, string RegionNameValue)
		{
			if (RegionNameValue == null)
			{
				RegionName = null;
				return;
			}

			RegionNameValue = RegionNameValue.Trim(TrimCharacters);
			RegionNameValue = HttpUtility.HtmlDecode(RegionNameValue);

			if (RegionNameValue.Length == 0)
			{
				RegionName = null;
				return;
			}

			var RegionNameEntry = await
				(from regionname in dbContext.RegionNames
				 where regionname.Value == RegionNameValue
				 select regionname)
				.FirstOrDefaultAsync();

			if (RegionNameEntry == null)
			{
				RegionNameEntry = new RegionName();
				RegionNameEntry.Value = RegionNameValue;

				dbContext.Entry(RegionNameEntry).State = EntityState.Added;
			}

			RegionName = RegionNameEntry;
		}

		public async Task SetCityAsync(ApplicationDbContext dbContext, string CityValue)
		{
			if (CityValue == null)
			{
				City = null;
				return;
			}

			CityValue = CityValue.Trim(TrimCharacters);
			CityValue = HttpUtility.HtmlDecode(CityValue);

			if (CityValue.Length == 0)
			{
				City = null;
				return;
			}

			var CityEntry = await
				(from city in dbContext.Cities
				 where city.Value == CityValue
				 select city)
				.FirstOrDefaultAsync();

			if (CityEntry == null)
			{
				CityEntry = new City();
				CityEntry.Value = CityValue;

				dbContext.Entry(CityEntry).State = EntityState.Added;
			}

			City = CityEntry;
		}

		public async Task SetPostalCodeAsync(ApplicationDbContext dbContext, string PostalCodeValue)
		{
			if (PostalCodeValue == null)
			{
				PostalCode = null;
				return;
			}

			PostalCodeValue = PostalCodeValue.Trim(TrimCharacters);
			PostalCodeValue = HttpUtility.HtmlDecode(PostalCodeValue);

			if (PostalCodeValue.Length == 0)
			{
				PostalCode = null;
				return;
			}

			var PostalCodeEntry = await
				(from postalcode in dbContext.PostalCodes
				 where postalcode.Value == PostalCodeValue
				 select postalcode)
				.FirstOrDefaultAsync();

			if (PostalCodeEntry == null)
			{
				PostalCodeEntry = new PostalCode();
				PostalCodeEntry.Value = PostalCodeValue;

				dbContext.Entry(PostalCodeEntry).State = EntityState.Added;
			}

			PostalCode = PostalCodeEntry;
		}

		public async Task SetTimeZoneAsync(ApplicationDbContext dbContext, string TimeZoneValue)
		{
			if (TimeZoneValue == null)
			{
				TimeZone = null;
				return;
			}

			TimeZoneValue = TimeZoneValue.Trim(TrimCharacters);
			TimeZoneValue = HttpUtility.HtmlDecode(TimeZoneValue);

			if (TimeZoneValue.Length == 0)
			{
				TimeZone = null;
				return;
			}

			var TimeZoneEntry = await
				(from timezone in dbContext.TimeZones
				 where timezone.Value == TimeZoneValue
				 select timezone)
				.FirstOrDefaultAsync();

			if (TimeZoneEntry == null)
			{
				TimeZoneEntry = new Compression.TimeZone();
				TimeZoneEntry.Value = TimeZoneValue;

				dbContext.Entry(TimeZoneEntry).State = EntityState.Added;
			}

			TimeZone = TimeZoneEntry;
		}

		public void Detach(ApplicationDbContext dbContext)
		{
			if (ISP != null)
			{
				dbContext.Entry(ISP).State = EntityState.Detached;
			}

			if (ContinentCode != null)
			{
				dbContext.Entry(ContinentCode).State = EntityState.Detached;
			}

			if (ContinentName != null)
			{
				dbContext.Entry(ContinentName).State = EntityState.Detached;
			}

			if (CountryCode != null)
			{
				dbContext.Entry(CountryCode).State = EntityState.Detached;
			}

			if (CountryName != null)
			{
				dbContext.Entry(CountryName).State = EntityState.Detached;
			}

			if (RegionCode != null)
			{
				dbContext.Entry(RegionCode).State = EntityState.Detached;
			}

			if (RegionName != null)
			{
				dbContext.Entry(RegionName).State = EntityState.Detached;
			}

			if (City != null)
			{
				dbContext.Entry(City).State = EntityState.Detached;
			}

			if (PostalCode != null)
			{
				dbContext.Entry(PostalCode).State = EntityState.Detached;
			}

			if (TimeZone != null)
			{
				dbContext.Entry(TimeZone).State = EntityState.Detached;
			}

			dbContext.Entry(this).State = EntityState.Detached;
		}

		// 212.69.15.0
		public string Representation()
		{
			return Classes.IPv4.Address.ToString(Address);
		}

		/* Если Source указан, возвращает булево - загружены ли сведения для указанного адреса из указанного источника
		 * Если Source НЕ указан, возвращает булево - загружены ли сведения для указанного адреса из любого источника
		*/
		public static async Task<bool> IsLoadedAsync(UInt32 Address, Source? Source = null)
		{
			// Transact-SQL
			string Query = $"SELECT COUNT_BIG(*) AS Count FROM IPv4Informations WHERE Address = {(Int32)Address}";

			if (Source != null)
			{
				Query += $" AND Source = {(Byte)Source}";
			}

			CountBig CountBig;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
				CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
			}

			if (CountBig.Count > 0)
			{
				return true;
			}

			return false;
		}

		/* Возвращает булево - загружены ли сведения для этого адреса из указанного источника
		 * Считаем, что текущий экземпляр уже сохранён в базе, т.е. сведения для него уже загружены
		*/
		public async Task<bool> IsLoadedAsync(Source Source)
		{
			if (this.Source == Source)
			{
				return true;
			}

			return await IsLoadedAsync(Address, Source);
		}

		// Общее количество записей в таблице
		public static async Task<UInt64> GetRecordsCountAsync()
		{
			/* Transact-SQL, Querying Dynamic Management Views
			 * 
			 * Indexes.index_id = 1    -   Clustered index
			 * Objects.is_ms_shipped = 0    -    Object is NOT created by an internal SQL Server component
			*/
			string Query =
@"
SELECT PartitionStats.row_count AS Count
FROM sys.indexes AS Indexes
INNER JOIN sys.objects AS Objects ON Indexes.object_id = Objects.object_id
INNER JOIN sys.dm_db_partition_stats AS PartitionStats ON Indexes.object_id = PartitionStats.object_id AND Indexes.index_id = PartitionStats.index_id
WHERE Indexes.index_id = 1 AND Objects.is_ms_shipped = 0 AND Objects.name = 'IPv4Informations'
";

			CountBig CountBig;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
			}

			return (UInt64)CountBig.Count;
		}
	}

	public class InformationConfiguration : IEntityTypeConfiguration<Information>
	{
		public void Configure(EntityTypeBuilder<Information> builder)
		{
			builder.Property(p => p.Address).HasColumnType("INT");

			/* 0 знаков в дробной части секунд (после запятой)
			 * Занимает на 2 байта меньше места, по сравнению с DATETIME2(7) (по умолчанию)
			 * Точность - в пределах секунды, здесь этого достаточно
			*/
			builder.Property(p => p.RetrieveTime).HasColumnType("DATETIME2(2)");
			builder.Property(p => p.ASN).HasColumnType("INT");
			builder.Property(p => p.Domain).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
