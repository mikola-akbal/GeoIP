using System;
using System.Collections.Generic;

namespace GeoIP.Classes.IPv4
{
	public class KeyCDNWebResponse
	{
		public UInt32 Address;
		public string Response;

		private static Object LockObject = new Object();
		private static List<KeyCDNWebResponse> KeyCDNWebResponseList = new List<KeyCDNWebResponse>();

		// Сохраняет адрес и ответ в хранилище
		public static void Save(UInt32 Address, string Response)
		{
			KeyCDNWebResponse NewKeyCDNWebResponse = new KeyCDNWebResponse();

			NewKeyCDNWebResponse.Address = Address;
			NewKeyCDNWebResponse.Response = Response;

			lock (LockObject)
			{
				KeyCDNWebResponseList.Add(NewKeyCDNWebResponse);
			}
		}

		/* Извлекает из хранилища адрес и ответ
		 * Возвращает null, если хранилище пустое
		*/
		public static KeyCDNWebResponse Retrieve()
		{
			KeyCDNWebResponse Result = null;

			lock (LockObject)
			{
				if (KeyCDNWebResponseList.Count > 0)
				{
					Result = KeyCDNWebResponseList[0];
					KeyCDNWebResponseList.RemoveAt(0);
				}
			}

			return Result;
		}

		/* Возвращает количество KeyCDNWebResponse в списке
		 * Без занятия LockObject - точность не важна,
		 * эта функция используецца для ограничения роста списка в бесконечность
		 * по достаточно высокому порогу, поэтому +/- несколько элементов не важны,
		 * а ускорение за счёт того, что не блокируюцца лишний раз потоки
		*/
		public static UInt32 Count()
		{
			return (UInt32)KeyCDNWebResponseList.Count;
		}
	}
}
