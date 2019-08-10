using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class CountryName
	{
		/* При 2.7 млн записей 73 варианта
		 * Берём в качестве Id - Byte, позволяющий 256 вариантов
		*/
		public Byte Id { get; set; }

		public string Name { get; set; }
	}

	public class CountryNameConfiguration : IEntityTypeConfiguration<CountryName>
	{
		public void Configure(EntityTypeBuilder<CountryName> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
