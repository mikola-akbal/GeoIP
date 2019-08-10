using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using HtmlAgilityPack;

namespace GeoIP.Controllers
{
	public class TaskController : BaseController
	{
		[HttpGet]
		public IActionResult ImportIPv4NetBlocks()
		{
			return View();
		}

		[HttpGet]
		public async Task ImportIPv4NetBlocksGo()
		{
			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
			await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Начало загрузки: {TimeBegin}");

			List<AS> ASs;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ASs = await
					(from aS in dbContext.ASs
					 select aS)
					.ToListAsync();
			}

			await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Количество AS: {ASs.Count}");

			UInt64 IPv4NetBlocksRetrieved = 0;

			while (ASs.Count > 0)
			{
				UInt64 CommonCount = 0;
				UInt64 SuccessfulCount = 0;

				List<AS> UnsuccessfulASNs = new List<AS>();

				foreach (AS AS in ASs)
				{
					string RequestString = $"https://ipinfo.io/AS{AS.Number}";

					string Content = await Cache.Retrieve(RequestString);

					if (Content == null)
					{
						HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
						Request.Headers.Add("Accept", "text/html");
						Request.Headers.Add("User-Agent", "HttpClientFactory");

						HttpClient Client = new HttpClient();

						/* При опросе в цикле через 8 или 12 результатов (две пробы) возвращает InternalServerError
						 * Вероятно, ограничение на частоту для роботов
						 * 
						 * Попробуем с паузой между запросами - не помогло, с 5 секундами получил 7 страниц
						 * 
						 * Попробуем просто без паузы запрашивать следующую страницу - вроде, работает:
						 * время от времени не удаёцца, бывает 2 раза подряд. Бывает 27 успешных, и только потом
						 * неуспешно. Бывает 4-минутная задержка ответа, но успешно.
						 * 
						 * Видимо, это такая защита сервиса от использования через HTML. Нарошные сбои или задержки,
						 * чтобы было неудобно, чтобы использовали платную версию. 
						*/

						HttpResponseMessage Response = await Client.SendAsync(Request);

						CommonCount++;

						if (!Response.IsSuccessStatusCode)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Получен HTTP StatusCode = {Response.StatusCode}. RequestString = {RequestString}. К следующему AS.");
							UnsuccessfulASNs.Add(AS);
							continue;
						}

						SuccessfulCount++;

						Content = await Response.Content.ReadAsStringAsync();

						await Cache.Save(RequestString, Content);
					}

					HtmlDocument HtmlDocument = new HtmlDocument();
					HtmlDocument.LoadHtml(Content);

					/* Удаляем существующие нетблоки
					 * 
					*/
					using (ApplicationDbContext dbContext = new ApplicationDbContext())
					{
						var PreviousIPv4NetBlocks = await
							(from ipv4netblock in dbContext.IPv4NetBlocks
							 where ipv4netblock.ASN == AS.Number
							 select ipv4netblock)
							.ToListAsync();

						dbContext.IPv4NetBlocks.RemoveRange(PreviousIPv4NetBlocks);
						await dbContext.SaveChangesAsync();
					}

					HtmlNode Table = HtmlDocument.DocumentNode.SelectSingleNode("//table[@id='block-table']");
					if (Table == null)
					{
						await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - отсуцтвует таблица с нетблоками IPv4.");
						continue;
					}

					HtmlNode TBody = Table.SelectSingleNode("./tbody");
					if (TBody == null)
					{
						await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в таблице отсуцтвует tbody.");
						continue;
					}

					HtmlNodeCollection Trs = TBody.SelectNodes("./tr");
					if (Trs == null)
					{
						await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в таблице отсуцтвуют строки.");
						continue;
					}

					foreach (HtmlNode Tr in Trs)
					{
						HtmlNode Td1 = Tr.SelectSingleNode("./td[1]");
						if (Td1 == null)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в tr отсуцтвует td1. Tr = {Tr.ToString()}.");
							continue;
						}

						HtmlNode A = Td1.SelectSingleNode("./a");
						if (A == null)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в td1 отсуцтвует a. Tr = {Tr.ToString()}.");
							continue;
						}

						string NetBlockAsString = A.InnerText;
						NetBlockAsString = NetBlockAsString.Trim(new char[] { ' ', '\t', '\r', '\n', '\v' });

						int IndexOfSlash = NetBlockAsString.IndexOf("/");
						if (IndexOfSlash < 0)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в NetBlockAsString отсуцтвует slash. NetBlockAsString = {NetBlockAsString}.");
							continue;
						}

						string AddressAsString = NetBlockAsString.Substring(0, IndexOfSlash);

						if (IndexOfSlash + 1 >= NetBlockAsString.Length)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - IndexOfSlash + 1 >= NetBlockAsString.Length. NetBlockAsString = {NetBlockAsString}.");
							continue;
						}

						string MaskAsString = NetBlockAsString.Substring(IndexOfSlash + 1);

						UInt32 Address;
						try
						{
							Address = GeoIP.Classes.IPv4.Address.ToUInt32(AddressAsString);
						}
						catch (FormatException exception)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - FormatException - адрес IPv4. exception = {exception.Message}. AddressAsString = {AddressAsString}.");
							continue;
						}

						Byte Mask;
						try
						{
							Mask = Byte.Parse(MaskAsString);
						}
						catch (FormatException exception)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - FormatException - mask. exception = {exception.Message}. MaskAsString = {MaskAsString}.");
							continue;
						}

						if (Mask > 32)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - Mask > 32. Tr = {Tr.ToString()}.");
							continue;
						}

						HtmlNode Td2 = Tr.SelectSingleNode("./td[2]");
						if (Td2 == null)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в tr отсуцтвует td2. Tr = {Tr.ToString()}.");
							continue;
						}

						HtmlNode Span = Td2.SelectSingleNode("./span");
						if (Span == null)
						{
							await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"{AS.Number} - в td2 отсуцтвует span. Tr = {Tr.ToString()}.");
							continue;
						}

						string Description = Span.InnerText;
						Description = Description.Trim(new char[] { ' ', '\t', '\r', '\n', '\v' });

						IEnumerable<string> Classes = Span.GetClasses();
						string NominalCountryCode = null;
						foreach (string Class in Classes)
						{
							if (Class == "flag")
							{
								continue;
							}

							// flag-ua
							if (Class.Length != 7)
							{
								continue;
							}

							string Prefix = Class.Substring(0, 5);
							if (Prefix != "flag-")
							{
								continue;
							}

							string Postfix = Class.Substring(5, 2);
							Postfix = Postfix.ToUpper();

							if (Country.IsCountryCodeCorrect(Postfix))
							{
								NominalCountryCode = Postfix;
								break;
							}
						}

						using (ApplicationDbContext dbContext = new ApplicationDbContext())
						{
							var NewIPv4NetBlock = new Models.IPv4.NetBlock();
							NewIPv4NetBlock.ASN = AS.Number;
							NewIPv4NetBlock.Address = Address;
							NewIPv4NetBlock.Mask = Mask;
							NewIPv4NetBlock.NominalCountryCode = NominalCountryCode;
							NewIPv4NetBlock.Description = Description;
							NewIPv4NetBlock.RetrieveTime = DateTime.UtcNow.ToLocalTime();

							dbContext.Entry(NewIPv4NetBlock).State = EntityState.Added;
							await dbContext.SaveChangesAsync();

							IPv4NetBlocksRetrieved++;
						}
					}
				}

				await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"SuccessfulCount = {SuccessfulCount}");
				await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"CommonCount = {CommonCount}");
				if (CommonCount > 0)
				{
					await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Success Rate = {Math.Round(((double)SuccessfulCount / (double)CommonCount) * 100, 2)} %");
				}

				await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"UnsuccessfulIPInfoASNs.Count = {UnsuccessfulASNs.Count}. Переход к следующей итерации.");
				ASs = UnsuccessfulASNs;
			}

			await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"IPv4NetBlocksRetrieved: {IPv4NetBlocksRetrieved}");

			DateTime TimeFinish = DateTime.UtcNow.ToLocalTime();
			await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Окончание загрузки: {TimeFinish}");

			TimeSpan TimeTaked = TimeFinish - TimeBegin;
			await Message.WriteAsync("Task.ImportIPv4NetBlocksGo", $"Это заняло: {TimeTaked}");
		}
	}
}
