using System;
using GeoIP.Classes;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using GeoIP.Models.Compression;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
