using System;
using GeoIP.Classes;
using System.Collections.Generic;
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





		public Byte? ContinentCodeId { get; set; }
		[ForeignKey("ContinentCodeId")]
		public ContinentCode ContinentCode { get; set; }





		public Byte? ContinentNameId { get; set; }
		[ForeignKey("ContinentNameId")]
		public ContinentName ContinentName { get; set; }





		public Byte? CountryCodeId { get; set; }
		[ForeignKey("CountryCodeId")]
		public CountryCode CountryCode { get; set; }





		public Byte? CountryNameId { get; set; }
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




		public Byte? TimeZoneId { get; set; }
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

		public async Task SetISPAsync(string ISPName)
		{
			if (ISPName == null)
			{
				ISP = null;
				return;
			}

			ISPName = ISPName.Trim(TrimCharacters);
			ISPName = HttpUtility.HtmlDecode(ISPName);

			if (ISPName.Length == 0)
			{
				ISP = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var ISPEntry = await
					(from isp in dbContext.ISPs
					 where isp.Name == ISPName
					 select isp)
					.FirstOrDefaultAsync();

				if (ISPEntry == null)
				{
					ISPEntry = new ISP();
					ISPEntry.Name = ISPName;

					dbContext.Entry(ISPEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				ISP = ISPEntry;

				/* Здесь сохранение не делаем - это делает вызывающий код
				 * Если сделать здесь, то во первых, изменение чужого контекста
				 * с исключением DbUpdateConcurrencyException. (dbContext
				 * нужно передавать параметром).
				 * Во-вторых, избыточность - сохранение делаецца и так вызывающим кодом.
				*/
			}
		}

		public async Task SetContinentCodeAsync(string ContinentCodeString)
		{
			if (ContinentCodeString == null)
			{
				ContinentCode = null;
				return;
			}

			ContinentCodeString = ContinentCodeString.Trim(TrimCharacters);
			ContinentCodeString = HttpUtility.HtmlDecode(ContinentCodeString);

			if (ContinentCodeString.Length == 0)
			{
				ContinentCode = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var ContinentCodeEntry = await
					(from continentcode in dbContext.ContinentCodes
					 where continentcode.Code == ContinentCodeString
					 select continentcode)
					.FirstOrDefaultAsync();

				if (ContinentCodeEntry == null)
				{
					ContinentCodeEntry = new ContinentCode();
					ContinentCodeEntry.Code = ContinentCodeString;

					dbContext.Entry(ContinentCodeEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				ContinentCode = ContinentCodeEntry;
			}
		}

		public async Task SetContinentNameAsync(string ContinentNameString)
		{
			if (ContinentNameString == null)
			{
				ContinentName = null;
				return;
			}

			ContinentNameString = ContinentNameString.Trim(TrimCharacters);
			ContinentNameString = HttpUtility.HtmlDecode(ContinentNameString);

			if (ContinentNameString.Length == 0)
			{
				ContinentName = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var ContinentNameEntry = await
					(from continentname in dbContext.ContinentNames
					 where continentname.Name == ContinentNameString
					 select continentname)
					.FirstOrDefaultAsync();

				if (ContinentNameEntry == null)
				{
					ContinentNameEntry = new ContinentName();
					ContinentNameEntry.Name = ContinentNameString;

					dbContext.Entry(ContinentNameEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				ContinentName = ContinentNameEntry;
			}
		}

		public async Task SetCountryCodeAsync(string CountryCodeString)
		{
			if (CountryCodeString == null)
			{
				CountryCode = null;
				return;
			}

			CountryCodeString = CountryCodeString.Trim(TrimCharacters);
			CountryCodeString = HttpUtility.HtmlDecode(CountryCodeString);

			if (CountryCodeString.Length == 0)
			{
				CountryCode = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var CountryCodeEntry = await
					(from countrycode in dbContext.CountryCodes
					 where countrycode.Code == CountryCodeString
					 select countrycode)
					.FirstOrDefaultAsync();

				if (CountryCodeEntry == null)
				{
					CountryCodeEntry = new CountryCode();
					CountryCodeEntry.Code = CountryCodeString;

					dbContext.Entry(CountryCodeEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				CountryCode = CountryCodeEntry;
			}
		}

		public async Task SetCountryNameAsync(string CountryNameString)
		{
			if (CountryNameString == null)
			{
				CountryName = null;
				return;
			}

			CountryNameString = CountryNameString.Trim(TrimCharacters);
			CountryNameString = HttpUtility.HtmlDecode(CountryNameString);

			if (CountryNameString.Length == 0)
			{
				CountryName = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var CountryNameEntry = await
					(from countryname in dbContext.CountryNames
					 where countryname.Name == CountryNameString
					 select countryname)
					.FirstOrDefaultAsync();

				if (CountryNameEntry == null)
				{
					CountryNameEntry = new CountryName();
					CountryNameEntry.Name = CountryNameString;

					dbContext.Entry(CountryNameEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				CountryName = CountryNameEntry;
			}
		}

		public async Task SetRegionCodeAsync(string RegionCodeString)
		{
			if (RegionCodeString == null)
			{
				RegionCode = null;
				return;
			}

			RegionCodeString = RegionCodeString.Trim(TrimCharacters);
			RegionCodeString = HttpUtility.HtmlDecode(RegionCodeString);

			if (RegionCodeString.Length == 0)
			{
				RegionCode = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var RegionCodeEntry = await
					(from regioncode in dbContext.RegionCodes
					 where regioncode.Code == RegionCodeString
					 select regioncode)
					.FirstOrDefaultAsync();

				if (RegionCodeEntry == null)
				{
					RegionCodeEntry = new RegionCode();
					RegionCodeEntry.Code = RegionCodeString;

					dbContext.Entry(RegionCodeEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				RegionCode = RegionCodeEntry;
			}
		}

		public async Task SetRegionNameAsync(string RegionNameString)
		{
			if (RegionNameString == null)
			{
				RegionName = null;
				return;
			}

			RegionNameString = RegionNameString.Trim(TrimCharacters);
			RegionNameString = HttpUtility.HtmlDecode(RegionNameString);

			if (RegionNameString.Length == 0)
			{
				RegionName = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var RegionNameEntry = await
					(from regionname in dbContext.RegionNames
					 where regionname.Name == RegionNameString
					 select regionname)
					.FirstOrDefaultAsync();

				if (RegionNameEntry == null)
				{
					RegionNameEntry = new RegionName();
					RegionNameEntry.Name = RegionNameString;

					dbContext.Entry(RegionNameEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				RegionName = RegionNameEntry;
			}
		}

		public async Task SetCityAsync(string CityName)
		{
			if (CityName == null)
			{
				City = null;
				return;
			}

			CityName = CityName.Trim(TrimCharacters);
			CityName = HttpUtility.HtmlDecode(CityName);

			if (CityName.Length == 0)
			{
				City = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var CityEntry = await
					(from city in dbContext.Cities
					 where city.Name == CityName
					 select city)
					.FirstOrDefaultAsync();

				if (CityEntry == null)
				{
					CityEntry = new City();
					CityEntry.Name = CityName;

					dbContext.Entry(CityEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				City = CityEntry;
			}
		}

		public async Task SetPostalCodeAsync(string PostalCodeString)
		{
			if (PostalCodeString == null)
			{
				PostalCode = null;
				return;
			}

			PostalCodeString = PostalCodeString.Trim(TrimCharacters);
			PostalCodeString = HttpUtility.HtmlDecode(PostalCodeString);

			if (PostalCodeString.Length == 0)
			{
				PostalCode = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var PostalCodeEntry = await
					(from postalcode in dbContext.PostalCodes
					 where postalcode.Code == PostalCodeString
					 select postalcode)
					.FirstOrDefaultAsync();

				if (PostalCodeEntry == null)
				{
					PostalCodeEntry = new PostalCode();
					PostalCodeEntry.Code = PostalCodeString;

					dbContext.Entry(PostalCodeEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				PostalCode = PostalCodeEntry;
			}
		}

		public async Task SetTimeZoneAsync(string TimeZoneName)
		{
			if (TimeZoneName == null)
			{
				TimeZone = null;
				return;
			}

			TimeZoneName = TimeZoneName.Trim(TrimCharacters);
			TimeZoneName = HttpUtility.HtmlDecode(TimeZoneName);

			if (TimeZoneName.Length == 0)
			{
				TimeZone = null;
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var TimeZoneEntry = await
					(from timezone in dbContext.TimeZones
					 where timezone.Name == TimeZoneName
					 select timezone)
					.FirstOrDefaultAsync();

				if (TimeZoneEntry == null)
				{
					TimeZoneEntry = new Compression.TimeZone();
					TimeZoneEntry.Name = TimeZoneName;

					dbContext.Entry(TimeZoneEntry).State = EntityState.Added;
					await dbContext.SaveChangesAsync();
				}

				TimeZone = TimeZoneEntry;
			}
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
			builder.Property(p => p.RetrieveTime).HasColumnType("DATETIME2(0)");
			builder.Property(p => p.ASN).HasColumnType("INT");
			builder.Property(p => p.Domain).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
