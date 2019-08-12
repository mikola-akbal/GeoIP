using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class PostalCode
	{
		/* При 2.7 млн записей 1758 вариантa
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		 * Для Украины и близлежащих земель должно хватить,
		 * большее не планируецца
		*/
		public Int16 Id { get; set; }

		public string Value { get; set; }







		public static async Task<string> GetValue(Int16 Id)
		{
			PostalCode PostalCode;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				PostalCode = await
					(from postalcode in dbContext.PostalCodes
					 where postalcode.Id == Id
					 select postalcode)
					.FirstOrDefaultAsync();
			}

			if (PostalCode != null)
			{
				return PostalCode.Value;
			}

			return null;
		}
	}

	public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
	{
		public void Configure(EntityTypeBuilder<PostalCode> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
