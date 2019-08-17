using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace GeoIP.Models.IPv4.Response
{
	/* Для увеличения потока. Один поток получает данные от API KeyCDN,
	 * а другой поток эти ответы парсит.
	*/
	public class KeyCDNAPIResponse
	{
		public Int64 Id { get; set; }

		public UInt32 Address { get; set; }
		public string Response { get; set; }
	}

	public class KeyCDNAPIResponseConfiguration : IEntityTypeConfiguration<KeyCDNAPIResponse>
	{
		public void Configure(EntityTypeBuilder<KeyCDNAPIResponse> builder)
		{
			builder.Property(p => p.Address).HasColumnType("INT");

			builder.Property(p => p.Response).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
