using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class RegionName
	{
		/* При 2.7 млн записей 253 вариантa
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		 * Число регионов может увеличицца - если добавяцца другие земли
		*/
		public Int16 Id { get; set; }

		public string Name { get; set; }
	}

	public class RegionNameConfiguration : IEntityTypeConfiguration<RegionName>
	{
		public void Configure(EntityTypeBuilder<RegionName> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
