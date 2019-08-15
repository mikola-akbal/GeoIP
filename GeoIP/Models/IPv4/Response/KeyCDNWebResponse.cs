using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace GeoIP.Models.IPv4.Response
{
	/* Для увеличения потока. Несколько потоков получают страницы от KeyCDN,
	 * и несколько потоков эти ответы парсят.
	*/
	public class KeyCDNWebResponse
	{
		public Int64 Id { get; set; }

		public UInt32 Address { get; set; }
		public string Response { get; set; }
	}

	public class KeyCDNWebResponseConfiguration : IEntityTypeConfiguration<KeyCDNWebResponse>
	{
		public void Configure(EntityTypeBuilder<KeyCDNWebResponse> builder)
		{
			builder.Property(p => p.Address).HasColumnType("INT");

			builder.Property(p => p.Response).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
