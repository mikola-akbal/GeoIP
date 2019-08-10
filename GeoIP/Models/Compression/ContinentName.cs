using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class ContinentName
	{
		/* При 2.7 млн записей 8 вариантов
		 * Берём в качестве Id - Byte, позволяющий 256 вариантов
		*/
		public Byte Id { get; set; }

		public string Name { get; set; }
	}

	public class ContinentNameConfiguration : IEntityTypeConfiguration<ContinentName>
	{
		public void Configure(EntityTypeBuilder<ContinentName> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
