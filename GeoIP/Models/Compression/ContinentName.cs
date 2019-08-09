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






		public static async Task<string> GetName(Byte Id)
		{
			ContinentName ContinentName;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ContinentName = await
					(from continentname in dbContext.ContinentNames
					 where continentname.Id == Id
					 select continentname)
					.FirstOrDefaultAsync();
			}

			if (ContinentName != null)
			{
				return ContinentName.Name;
			}

			return null;
		}
	}

	public class ContinentNameConfiguration : IEntityTypeConfiguration<ContinentName>
	{
		public void Configure(EntityTypeBuilder<ContinentName> builder)
		{
			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
