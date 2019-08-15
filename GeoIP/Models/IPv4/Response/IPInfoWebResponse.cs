using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace GeoIP.Models.IPv4.Response
{
	/* Для уплотнения потока: один поток получает ответы от IPInfo,
	 * а другой их парсит и сохраняет в БД
	*/
	public class IPInfoWebResponse
	{
		public Int64 Id { get; set; }

		public UInt32 Address { get; set; }
		public string Response { get; set; }
	}

	public class IPInfoWebResponseConfiguration : IEntityTypeConfiguration<IPInfoWebResponse>
	{
		public void Configure(EntityTypeBuilder<IPInfoWebResponse> builder)
		{
			builder.Property(p => p.Address).HasColumnType("INT");

			builder.Property(p => p.Response).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
