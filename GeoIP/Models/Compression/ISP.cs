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

		public string Value { get; set; }








		public static async Task<string> GetValue(Int16 Id)
		{
			ISP ISP;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ISP = await
					(from isp in dbContext.ISPs
					 where isp.Id == Id
					 select isp)
					.FirstOrDefaultAsync();
			}

			if (ISP != null)
			{
				return ISP.Value;
			}

			return null;
		}
	}

	public class ISPConfiguration : IEntityTypeConfiguration<ISP>
	{
		public void Configure(EntityTypeBuilder<ISP> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
