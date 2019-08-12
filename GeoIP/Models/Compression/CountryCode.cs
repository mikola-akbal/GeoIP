using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.Compression
{
	public class CountryCode
	{
		/* При 2.7 млн записей 71 вариант
		 * Byte в качестве Id даёт проблемы - похоже, что не может быть IdentityColumn
		 * с автогенерацией значения. Даже если явно дописываю это свойство в миграции,
		 * при вставке значения получаю ошибку - EF Core пытаецца вставлять явно.
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Code { get; set; }







		public static async Task<string> GetCode(Int16 Id)
		{
			CountryCode CountryCode;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				CountryCode = await
					(from countrycode in dbContext.CountryCodes
					 where countrycode.Id == Id
					 select countrycode)
					.FirstOrDefaultAsync();
			}

			if (CountryCode != null)
			{
				return CountryCode.Code;
			}

			return null;
		}
	}

	public class CountryCodeConfiguration : IEntityTypeConfiguration<CountryCode>
	{
		public void Configure(EntityTypeBuilder<CountryCode> builder)
		{
			builder.Property(p => p.Code).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
