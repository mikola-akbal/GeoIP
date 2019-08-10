using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace GeoIP.Classes.IPv4
{
	public static class Address
	{
		/* Преобразует адрес IPv4 в виде строки в UInt32
		 * Intel Byte Order
		*/
		public static UInt32 ToUInt32(string AddressString)
		{
			IPAddress IPAddress;
			try
			{
				IPAddress = IPAddress.Parse(AddressString);
			}
			catch (FormatException exception)
			{
				throw new FormatException("Неправильный формат IP адреса. " + exception.Message);
			}

			if (IPAddress.AddressFamily != AddressFamily.InterNetwork)
			{
				throw new FormatException("Это не IPv4 адрес");
			}

			byte[] IPAddressBytes = IPAddress.GetAddressBytes();
			if (IPAddressBytes.Count() != 4)
			{
				throw new FormatException("ipv4AddressBytes.Count() != 4");
			}

			// Network Byte Order => Intel Byte Order
			Array.Reverse(IPAddressBytes);

			return (UInt32)BitConverter.ToInt32(IPAddressBytes);
		}

		/* Преобразует адрес IPv4 в виде UInt32 в строку
		 * Intel Byte Order
		*/
		public static string ToString(UInt32 AddressUInt32)
		{
			byte[] Bytes = BitConverter.GetBytes(AddressUInt32);
			return $"{Bytes[3]}.{Bytes[2]}.{Bytes[1]}.{Bytes[0]}";
		}
	}
}
