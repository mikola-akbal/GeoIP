using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class RegionCode
	{
		/* При 2.7 млн записей 188 вариантов
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		 * Число регионов может увеличицца - если добавяцца другие земли
		*/
		public Int16 Id { get; set; }

		public string Code { get; set; }
	}

	public class RegionCodeConfiguration : IEntityTypeConfiguration<RegionCode>
	{
		public void Configure(EntityTypeBuilder<RegionCode> builder)
		{
			builder.Property(p => p.Code).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
