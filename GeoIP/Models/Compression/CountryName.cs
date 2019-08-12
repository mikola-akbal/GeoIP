using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class CountryName
	{
		/* При 2.7 млн записей 73 варианта
		 * Byte в качестве Id даёт проблемы - похоже, что не может быть IdentityColumn
		 * с автогенерацией значения. Даже если явно дописываю это свойство в миграции,
		 * при вставке значения получаю ошибку - EF Core пытаецца вставлять явно.
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Value { get; set; }






		public static async Task<string> GetValue(Int16 Id)
		{
			CountryName CountryName;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				CountryName = await
					(from countryname in dbContext.CountryNames
					 where countryname.Id == Id
					 select countryname)
					.FirstOrDefaultAsync();
			}

			if (CountryName != null)
			{
				return CountryName.Value;
			}

			return null;
		}
	}

	public class CountryNameConfiguration : IEntityTypeConfiguration<CountryName>
	{
		public void Configure(EntityTypeBuilder<CountryName> builder)
		{
			builder.Property(p => p.Value).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
