using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class TimeZone
	{
		/* При 2.7 млн записей 75 вариантов
		 * Берём в качестве Id - Byte, позволяющий 256 вариантов
		*/
		public Byte Id { get; set; }

		public string Name { get; set; }






		public static async Task<string> GetName(Byte Id)
		{
			TimeZone TimeZone;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				TimeZone = await
					(from timezone in dbContext.TimeZones
					 where timezone.Id == Id
					 select timezone)
					.FirstOrDefaultAsync();
			}

			if (TimeZone != null)
			{
				return TimeZone.Name;
			}

			return null;
		}
	}

	public class TimeZoneConfiguration : IEntityTypeConfiguration<TimeZone>
	{
		public void Configure(EntityTypeBuilder<TimeZone> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
