using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace GeoIP.Models.IPv4.Response
{
	/* Для увеличения потока. Несколько потоков получают страницы от IPInfo,
	 * и несколько потоков эти ответы парсят.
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
