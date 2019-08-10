using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class ContinentCode
	{
		/* При 2.7 млн записей 8 вариантов
		 * Берём в качестве Id - Byte, позволяющий 256 вариантов
		*/
		public Byte Id { get; set; }

		public string Code { get; set; }
	}

	public class ContinentCodeConfiguration : IEntityTypeConfiguration<ContinentCode>
	{
		public void Configure(EntityTypeBuilder<ContinentCode> builder)
		{
			builder.Property(p => p.Code).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
