using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class ISP
	{
		/* При 2.5 миллионах записей, вариантов ISP (по Украине) всего 3612
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Name { get; set; }
	}

	public class ISPConfiguration : IEntityTypeConfiguration<ISP>
	{
		public void Configure(EntityTypeBuilder<ISP> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
