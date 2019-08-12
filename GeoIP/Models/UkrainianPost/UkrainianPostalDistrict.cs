using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.UkrainianPost
{
	public class UkrainianPostalDistrict
	{
		public Int64 Id { get; set; }

		/* Диапазон кодов, принадлежащих этому району
		 * Например, 44300 - 44399
		*/
		public UInt32 CodeBegin { get; set; }
		public UInt32 CodeEnd { get; set; }

		public string Name { get; set; }








		public static async Task<string> GetNameAsync(UInt32 Code)
		{
			UkrainianPostalDistrict UkrainianPostalDistrict;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				UkrainianPostalDistrict = await
					(from ukrainianpostaldistrict in dbContext.UkrainianPostalDistricts
					 where Code >= ukrainianpostaldistrict.CodeBegin &&
						   Code <= ukrainianpostaldistrict.CodeEnd
					 select ukrainianpostaldistrict)
					.FirstOrDefaultAsync();
			}

			if (UkrainianPostalDistrict != null)
			{
				return UkrainianPostalDistrict.Name;
			}

			return null;
		}
	}

	public class UkrainianPostalDistrictConfiguration : IEntityTypeConfiguration<UkrainianPostalDistrict>
	{
		public void Configure(EntityTypeBuilder<UkrainianPostalDistrict> builder)
		{
			builder.Property(p => p.CodeBegin).HasColumnType("INT");
			builder.Property(p => p.CodeEnd).HasColumnType("INT");

			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
