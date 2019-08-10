using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.IPv4
{
	public class NetBlock
	{
		public Int64 Id { get; set; }

		/* ASN - Autonomous System Number
		 * 32-битное число, идентификатор автономной системы
		*/
		public UInt32 ASN { get; set; }

		/* Адрес блока - маска ниже
		 * Intel Byte Order
		*/
		public UInt32 Address { get; set; }

		// Маска - число значащих битов в адресе блока - 0...32
		public Byte Mask { get; set; }

		/* Номинальная земля, которой принадлежит нетблок
		 * Двухбуквенный код ISO 3166-1
		 * Сведения из IPInfo, фактическая земля может отличацца
		*/
		public string NominalCountryCode { get; set; }

		// Описание
		public string Description { get; set; }

		public DateTime RetrieveTime { get; set; }
















		// 212.69.15.0/24
		public string Representation()
		{
			return Classes.IPv4.Address.ToString(Address) + "/" + Mask;
		}

		/* Младший адрес в нетблоке
		 * Intel Byte Order
		*/
		public UInt32 LessAddress()
		{
			if (Mask > 32)
			{
				throw new ArgumentOutOfRangeException("Mask", "AddressIPv4 Mask > 32");
			}

			UInt32 LessAddressMask;
			if (Mask == 0)
			{
				LessAddressMask = 0x00000000;
			}
			else
			{
				LessAddressMask = (UInt32)0xFFFFFFFF << (32 - Mask);
			}

			return (Address & LessAddressMask);
		}

		/* Старший адрес в нетблоке
		 * Intel Byte Order
		*/
		public UInt32 GreaterAddress()
		{
			if (Mask > 32)
			{
				throw new ArgumentOutOfRangeException("Mask", "AddressIPv4 Mask > 32");
			}

			UInt32 GreaterAddressMask;
			if (Mask == 32)
			{
				GreaterAddressMask = 0x00000000;
			}
			else
			{
				GreaterAddressMask = (UInt32)0xFFFFFFFF >> Mask;
			}

			return (Address | GreaterAddressMask);
		}

		/* Ёмкость нетблока
		 * Количество адресов в нетблоке
		*/
		public UInt64 Capacity()
		{
			return (UInt64)0x0000000000000001 << (32 - Mask);
		}
	}

	public class NetBlockConfiguration : IEntityTypeConfiguration<NetBlock>
	{
		public void Configure(EntityTypeBuilder<NetBlock> builder)
		{
			builder.Property(p => p.ASN).HasColumnType("INT");
			builder.Property(p => p.Address).HasColumnType("INT");

			builder.Property(p => p.NominalCountryCode).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Description).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.RetrieveTime).HasColumnType("DATETIME2(0)");
		}
	}
}
