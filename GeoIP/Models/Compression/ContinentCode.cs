using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace GeoIP.Models.Compression
{
	public class ContinentCode
	{
		/* При 2.7 млн записей 8 вариантов
		 * Byte в качестве Id даёт проблемы - похоже, что не может быть IdentityColumn
		 * с автогенерацией значения. Даже если явно дописываю это свойство в миграции,
		 * при вставке значения получаю ошибку - EF Core пытаецца вставлять явно.
		 * Берём в качестве Id - Int16, позволяющий 65536 вариантов
		*/
		public Int16 Id { get; set; }

		public string Code { get; set; }
	}

	public class ContinentCodeConfiguration : IEntityTypeConfiguration<ContinentCode>
	{
		public void Configure(EntityTypeBuilder<ContinentCode> builder)
		{
			builder.Property(p => p.Code).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
