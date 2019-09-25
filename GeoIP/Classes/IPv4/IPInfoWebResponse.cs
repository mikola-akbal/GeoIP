using System;
using System.Collections.Generic;

namespace GeoIP.Classes.IPv4
{
	public class IPInfoWebResponse
	{
		public UInt32 Address;
		public string Response;

		private static Object LockObject = new Object();
		private static List<IPInfoWebResponse> IPInfoWebResponseList = new List<IPInfoWebResponse>();

		// Сохраняет адрес и ответ в хранилище
		public static void Save(UInt32 Address, string Response)
		{
			IPInfoWebResponse NewIPInfoWebResponse = new IPInfoWebResponse();

			NewIPInfoWebResponse.Address = Address;
			NewIPInfoWebResponse.Response = Response;

			lock (LockObject)
			{
				IPInfoWebResponseList.Add(NewIPInfoWebResponse);
			}
		}

		/* Извлекает из хранилища адрес и ответ
		 * Возвращает null, если хранилище пустое
		*/
		public static IPInfoWebResponse Retrieve()
		{
			IPInfoWebResponse Result = null;

			lock (LockObject)
			{
				if (IPInfoWebResponseList.Count > 0)
				{
					Result = IPInfoWebResponseList[0];
					IPInfoWebResponseList.RemoveAt(0);
				}
			}

			return Result;
		}

		/* Возвращает количество IPInfoWebResponse в списке
		 * Без занятия LockObject - точность не важна,
		 * эта функция используецца для ограничения роста списка в бесконечность
		 * по достаточно высокому порогу, поэтому +/- несколько элементов не важны,
		 * а ускорение за счёт того, что не блокируюцца лишний раз потоки
		*/
		public static UInt32 Count()
		{
			return (UInt32)IPInfoWebResponseList.Count;
		}
	}
}
