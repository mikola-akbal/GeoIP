using System;
using System.Collections.Generic;

namespace GeoIP.Classes.IPv4
{
	public class IPStackAPIResponse
	{
		public UInt32 Address;
		public string Response;

		private static Object LockObject = new Object();
		private static List<IPStackAPIResponse> IPStackAPIResponseList = new List<IPStackAPIResponse>();

		// Сохраняет адрес и ответ в хранилище
		public static void Save(UInt32 Address, string Response)
		{
			IPStackAPIResponse NewIPStackAPIResponse = new IPStackAPIResponse();

			NewIPStackAPIResponse.Address = Address;
			NewIPStackAPIResponse.Response = Response;

			lock (LockObject)
			{
				IPStackAPIResponseList.Add(NewIPStackAPIResponse);
			}
		}

		/* Извлекает из хранилища адрес и ответ
		 * Возвращает null, если хранилище пустое
		*/
		public static IPStackAPIResponse Retrieve()
		{
			IPStackAPIResponse Result = null;

			lock (LockObject)
			{
				if (IPStackAPIResponseList.Count > 0)
				{
					Result = IPStackAPIResponseList[0];
					IPStackAPIResponseList.RemoveAt(0);
				}
			}

			return Result;
		}

		/* Возвращает количество IPStackAPIResponse в списке
		 * Без занятия LockObject - точность не важна,
		 * эта функция используецца для ограничения роста списка в бесконечность
		 * по достаточно высокому порогу, поэтому +/- несколько элементов не важны,
		 * а ускорение за счёт того, что не блокируюцца лишний раз потоки
		*/
		public static UInt32 Count()
		{
			return (UInt32)IPStackAPIResponseList.Count;
		}
	}
}
