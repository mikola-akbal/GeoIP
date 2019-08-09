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






		public static async Task<string> GetCode(Byte Id)
		{
			ContinentCode ContinentCode;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ContinentCode = await
					(from continentcode in dbContext.ContinentCodes
					 where continentcode.Id == Id
					 select continentcode)
					.FirstOrDefaultAsync();
			}

			if (ContinentCode != null)
			{
				return ContinentCode.Code;
			}

			return null;
		}
	}

	public class ContinentCodeConfiguration : IEntityTypeConfiguration<ContinentCode>
	{
		public void Configure(EntityTypeBuilder<ContinentCode> builder)
		{
			builder.Property(p => p.Code).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
