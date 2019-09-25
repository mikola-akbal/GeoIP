using System;
using System.Collections.Generic;

namespace GeoIP.Classes.IPv4
{
	public class KeyCDNAPIResponse
	{
		public UInt32 Address;
		public string Response;

		private static Object LockObject = new Object();
		private static List<KeyCDNAPIResponse> KeyCDNAPIResponseList = new List<KeyCDNAPIResponse>();

		// Сохраняет адрес и ответ в хранилище
		public static void Save(UInt32 Address, string Response)
		{
			KeyCDNAPIResponse NewKeyCDNAPIResponse = new KeyCDNAPIResponse();

			NewKeyCDNAPIResponse.Address = Address;
			NewKeyCDNAPIResponse.Response = Response;

			lock (LockObject)
			{
				KeyCDNAPIResponseList.Add(NewKeyCDNAPIResponse);
			}
		}

		/* Извлекает из хранилища адрес и ответ
		 * Возвращает null, если хранилище пустое
		*/
		public static KeyCDNAPIResponse Retrieve()
		{
			KeyCDNAPIResponse Result = null;

			lock (LockObject)
			{
				if (KeyCDNAPIResponseList.Count > 0)
				{
					Result = KeyCDNAPIResponseList[0];
					KeyCDNAPIResponseList.RemoveAt(0);
				}
			}

			return Result;
		}

		/* Возвращает количество KeyCDNAPIResponse в списке
		 * Без занятия LockObject - точность не важна,
		 * эта функция используецца для ограничения роста списка в бесконечность
		 * по достаточно высокому порогу, поэтому +/- несколько элементов не важны,
		 * а ускорение за счёт того, что не блокируюцца лишний раз потоки
		*/
		public static UInt32 Count()
		{
			return (UInt32)KeyCDNAPIResponseList.Count;
		}
	}
}
