using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class City
	{
		/* При 2.7 млн записей 1363 вариантa
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		 * Для Украины и близлежащих земель должно хватить,
		 * большее не планируецца
		*/
		public Int16 Id { get; set; }

		public string Value { get; set; }






		public static async Task<string> GetValue(Int16 Id)
		{
			City City;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				City = await
					(from city in dbContext.Cities
					 where city.Id == Id
					 select city)
					.FirstOrDefaultAsync();
			}

			if (City != null)
			{
				return City.Value;
			}

			return null;
		}
	}

	public class CityConfiguration : IEntityTypeConfiguration<City>
	{
		public void Configure(EntityTypeBuilder<City> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
