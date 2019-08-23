using System;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using System.Collections.Generic;

namespace GeoIP.Controllers
{
	public class IPStackController : BaseController
	{
		/* Для работы в связке со скриптом JScript, инжектируемым на страницу ipstack.com
		 * Вызываецца этим скриптом
		 * Возвращает адрес IPv4 в текстовом представлении (например, 212.92.83.14),
		 * для которого ещё не получены сведения из IPStack
		*/
		[EnableCors("IPStackPolicy")]
		[HttpGet]
		public async Task<string> GetRandomIPv4NotRetrieved()
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var IPv4NetBlock = await Models.IPv4.NetBlock.GetRandomNotCompletedNetBlockAsync(dbContext, Source.IPStack);
				if (IPv4NetBlock == null)
				{
					return null;
				}

				/* Для более полного покрытия пространства адресов,
				 * будем выбирать случайные адреса, по которым не получены сведения
				 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
				 * уже полученные сведения сведениями из других источников,
				 * верни в вызов этой функции параметр Source.IPStack.
				*/
				List<UInt32> Addresses = await IPv4NetBlock.GetRandomNotRetrievedAddressesAsync(dbContext, 1, Source.IPStack);
				if (Addresses.Count > 0)
				{
					List<UInt32>.Enumerator Enumerator = Addresses.GetEnumerator();
					Enumerator.MoveNext();
					return Classes.IPv4.Address.ToString(Enumerator.Current);
				}

				return null;
			}
		}

		[EnableCors("IPStackPolicy")]
		[HttpPost]
		public async Task WebDataIPv4(string Data)
		{
			try
			{
				await Classes.IPv4.IPStack.WebData(Data);
			}
			catch (Exception Exception)
			{
				Message.Write("IPStackController.WebDataIPv4", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("IPStackController.WebDataIPv4", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
		}
	}
}
