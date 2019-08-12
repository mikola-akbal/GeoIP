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
		 * Byte в качестве Id даёт проблемы - похоже, что не может быть IdentityColumn
		 * с автогенерацией значения. Даже если явно дописываю это свойство в миграции,
		 * при вставке значения получаю ошибку - EF Core пытаецца вставлять явно.
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Value { get; set; }






		public static async Task<string> GetValue(Int16 Id)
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
				return ContinentName.Value;
			}

			return null;
		}
	}

	public class ContinentNameConfiguration : IEntityTypeConfiguration<ContinentName>
	{
		public void Configure(EntityTypeBuilder<ContinentName> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
