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
		 * Byte в качестве Id даёт проблемы - похоже, что не может быть IdentityColumn
		 * с автогенерацией значения. Даже если явно дописываю это свойство в миграции,
		 * при вставке значения получаю ошибку - EF Core пытаецца вставлять явно.
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Value { get; set; }








		public static async Task<string> GetValue(Int16 Id)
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
				return TimeZone.Value;
			}

			return null;
		}
	}

	public class TimeZoneConfiguration : IEntityTypeConfiguration<TimeZone>
	{
		public void Configure(EntityTypeBuilder<TimeZone> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
