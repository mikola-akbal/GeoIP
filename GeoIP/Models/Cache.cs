using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models
{
	public class Cache
	{
		public Int64 Id { get; set; }

		public string URL { get; set; }

		public string Content { get; set; }

		public DateTime Time { get; set; }






		public static async Task Save(string URL, string Content)
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var Cache = await
					(from cache in dbContext.Caches
					 where cache.URL == URL
					 select cache)
					.FirstOrDefaultAsync();

				if (Cache == null)
				{
					Cache = new Cache();
					Cache.URL = URL;
					dbContext.Entry(Cache).State = EntityState.Added;
				}

				Cache.Content = Content;
				Cache.Time = DateTime.UtcNow.ToLocalTime();

				await dbContext.SaveChangesAsync();
			}
		}

		// null, если в кэше такого URL нет
		public static async Task<string> Retrieve(string URL)
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var Cache = await
					(from cache in dbContext.Caches
					 where cache.URL == URL
					 select cache)
					.FirstOrDefaultAsync();

				if (Cache != null)
				{
					return Cache.Content;
				}

				return null;
			}
		}
	}

	public class CacheConfiguration : IEntityTypeConfiguration<Cache>
	{
		public void Configure(EntityTypeBuilder<Cache> builder)
		{
			builder.Property(p => p.URL).IsRequired();
			builder.Property(p => p.URL).HasMaxLength(900);

			builder.Property(p => p.Content).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Time).HasColumnType("DATETIME2(0)");
		}
	}
}
