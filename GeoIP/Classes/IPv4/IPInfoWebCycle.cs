using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using GeoIP.Models;
using GeoIP.Models.IPv4;
using GeoIP.Models.IPv4.Response;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;

namespace GeoIP.Classes.IPv4
{
	public static class IPInfoWebCycle
	{
		private static Timer Timer;

		private static Mutex AliveMutex = new Mutex();

		// Число получающих потоков и их мьютексы
		private const UInt64 RetrieveCount = 11;
		private static Mutex[] RetrieveMutexes = null;

		// Число парсящих потоков и их мьютексы
		private const UInt64 ParseCount = 20;
		private static Mutex[] ParseMutexes = null;

		private static void CreateMutexes()
		{
			RetrieveMutexes = new Mutex[RetrieveCount];
			for (UInt64 Index = 0; Index < RetrieveCount; Index++)
			{
				RetrieveMutexes[Index] = new Mutex();
			}

			ParseMutexes = new Mutex[ParseCount];
			for (UInt64 Index = 0; Index < ParseCount; Index++)
			{
				ParseMutexes[Index] = new Mutex();
			}
		}

		public static void Run()
		{
			CreateMutexes();

			Timer = new Timer(AliveThread, null, TimeSpan.Zero, TimeSpan.FromSeconds(15 * 60));
		}

		private static void AliveThread(object State)
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (!AliveMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				while (true)
				{
					for (UInt64 Index = 0; Index < RetrieveCount; Index++)
					{
						if (RetrieveMutexes[Index].WaitOne(0))
						{
							RetrieveMutexes[Index].ReleaseMutex();

							Thread retrieveThread = new Thread(RetrieveThread);
							retrieveThread.Start(Index);
						}
					}

					for (UInt64 Index = 0; Index < ParseCount; Index++)
					{
						if (ParseMutexes[Index].WaitOne(0))
						{
							ParseMutexes[Index].ReleaseMutex();

							Thread parseThread = new Thread(ParseThread);
							parseThread.Start(Index);
						}
					}

					Thread.Sleep(15 * 1000);
				}
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPInfoWebCycle.AliveThread", Exception);
			}
			finally
			{
				AliveMutex.ReleaseMutex();
			}
		}

		private static void RetrieveThread(object Parameter)
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			UInt64 Index = (UInt64)Parameter;

			if (!RetrieveMutexes[Index].WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = RetrieveCycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPInfoWebCycle.RetrieveThread", Exception);
			}
			finally
			{
				RetrieveMutexes[Index].ReleaseMutex();
			}
		}

		private static void ParseThread(object Parameter)
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			UInt64 Index = (UInt64)Parameter;

			if (!ParseMutexes[Index].WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = ParseCycle(Index);
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPInfoWebCycle.ParseThread", Exception);
			}
			finally
			{
				ParseMutexes[Index].ReleaseMutex();
			}
		}

		private static async Task RetrieveCycle()
		{
			try
			{
				DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
				await Message.WriteAsync("IPInfoWebCycle.RetrieveCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало получения: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						/* Для более полного покрытия пространства адресов,
						 * будем выбирать случайные адреса, по которым не получены сведения
						 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
						 * уже полученные сведения сведениями из других источников,
						 * верни в вызов этой функции параметр Source.IPInfo.
						*/
						NetBlock NetBlock = await NetBlock.GetRandomNotCompletedNetBlockAsync(dbContext);
						if (NetBlock == null)
						{
							continue;
						}

						/* Постоянные запросы к БД перегружают SQL сервер
						 * Поэтому не запрашиваем количество НЕполученных,
						 * а просто получаем какое-то постоянное количество
						 * адресов для каждого случайного нетблока.
						*/
						const UInt32 Count = 10;

						/* Для более полного покрытия пространства адресов,
						 * будем выбирать случайные адреса, по которым не получены сведения
						 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
						 * уже полученные сведения сведениями из других источников,
						 * верни в вызов этой функции параметр Source.IPInfo.
						*/
						List<UInt32> Addresses = await NetBlock.GetRandomNotRetrievedAddressesAsync(dbContext, Count);

						foreach (UInt32 Address in Addresses)
						{
							await RetrieveSingle(dbContext, Address);
						}
					}
				}
			}
			catch (DbUpdateException DbUpdateException)
			{
				Message.WriteDbUpdateException("IPInfoWebCycle.RetrieveCycle", DbUpdateException);
				Message.WriteException("IPInfoWebCycle.RetrieveCycle", DbUpdateException);
				throw new Exception("DbUpdateException in IPInfoWebCycle.RetrieveCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPInfoWebCycle.RetrieveCycle", Exception);
				throw new Exception("Exception in IPInfoWebCycle.RetrieveCycle", Exception);
			}
		}

		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		private static async Task RetrieveSingle(ApplicationDbContext dbContext, UInt32 Address)
		{
			string RequestString = "https://ipinfo.io/" + IPv4.Address.ToString(Address);

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "text/html");
			Request.Headers.Add("User-Agent", "HttpClient");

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

			HttpResponseMessage Response = null;
			try
			{
				Response = await HttpClient.SendAsync(Request);
			}
			/* HTTP ошибки не то, чтобы постоянно, но время от времени происходят
			 * Ошибки SSL, например
			 * Просто пропускаем
			*/
			catch (HttpRequestException)
			{
				return;
			}

			if (!Response.IsSuccessStatusCode)
			{
				return;
			}

			string Content = await Response.Content.ReadAsStringAsync();

			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(Content);

			HtmlNode SectionAddressDetailsSec = HtmlDocument.DocumentNode.SelectSingleNode("//section[@class='address-details-sec']");
			if (SectionAddressDetailsSec == null)
			{
				await Message.WriteAsync("IPInfoWebCycle.RetrieveSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. RequestString = {RequestString} - отсуцтвует 'section class='address-details-sec'.");
				return;
			}

			var IPInfoWebResponse = new IPInfoWebResponse();
			IPInfoWebResponse.Address = Address;
			IPInfoWebResponse.Response = SectionAddressDetailsSec.InnerHtml;
			dbContext.Entry(IPInfoWebResponse).State = EntityState.Added;

			await dbContext.SaveChangesAsync();

			dbContext.Entry(IPInfoWebResponse).State = EntityState.Detached;
		}

		private static async Task ParseCycle(UInt64 Index)
		{
			try
			{
				DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
				await Message.WriteAsync("IPInfoWebCycle.ParseCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало парсинга: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						var IPInfoWebResponse = await
							(from ipv4ipinfowebresponse in dbContext.IPv4IPInfoWebResponses
							 where ipv4ipinfowebresponse.Id % (Int64)ParseCount == (Int64)Index
							 select ipv4ipinfowebresponse)
							.FirstOrDefaultAsync();

						if (IPInfoWebResponse == null)
						{
							Thread.Sleep(250);
							continue;
						}

						dbContext.Entry(IPInfoWebResponse).State = EntityState.Detached;

						await ParseSingle(dbContext, IPInfoWebResponse);

						dbContext.Entry(IPInfoWebResponse).State = EntityState.Deleted;

						await dbContext.SaveChangesAsync();

						dbContext.Entry(IPInfoWebResponse).State = EntityState.Detached;
					}
				}
			}
			catch (DbUpdateException DbUpdateException)
			{
				Message.WriteDbUpdateException("IPInfoWebCycle.ParseCycle", DbUpdateException);
				Message.WriteException("IPInfoWebCycle.ParseCycle", DbUpdateException);
				throw new Exception("DbUpdateException in IPInfoWebCycle.ParseCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPInfoWebCycle.ParseCycle", Exception);
				throw new Exception("Exception in IPInfoWebCycle.ParseCycle", Exception);
			}
		}

		private static async Task ParseSingle(ApplicationDbContext dbContext, IPInfoWebResponse IPInfoWebResponse)
		{
			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(IPInfoWebResponse.Response);

			HtmlNode DivLocation = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block location-block']");
			if (DivLocation == null)
			{
				await Message.WriteAsync("IPInfoWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {Address.ToString(IPInfoWebResponse.Address)} - отсуцтвует 'div class='address-block location-block'.");
				return;
			}

			HtmlNode Ul = DivLocation.SelectSingleNode("./ul");
			if (Ul == null)
			{
				await Message.WriteAsync("IPInfoWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {Address.ToString(IPInfoWebResponse.Address)} - DivLocation - отсуцтвует Ul.");
				return;
			}

			HtmlNodeCollection Lis = Ul.SelectNodes("./li");
			if (Lis == null)
			{
				await Message.WriteAsync("IPInfoWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {Address.ToString(IPInfoWebResponse.Address)} - DivLocation - Ul - отсуцтвуют li.");
				return;
			}

			string CountryCode = null;
			string CountryName = null;
			string RegionName = null;
			string City = null;
			string PostalCode = null;
			float? Latitude = null;
			float? Longitude = null;

			foreach (HtmlNode Li in Lis)
			{
				HtmlNode Span1 = Li.SelectSingleNode("./span[1]");
				if (Span1 == null)
				{
					continue;
				}

				string Span1Text = Span1.InnerText;
				Span1Text = Span1Text.Trim(TrimCharacters);

				if (Span1Text == "Country")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					HtmlNode A = Span2.SelectSingleNode("./a");
					if (A == null)
					{
						continue;
					}

					IEnumerable<string> Classes = A.GetClasses();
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
							CountryCode = Postfix;
							break;
						}
					}

					CountryName = A.InnerText;
				}
				else if (Span1Text == "Region")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					RegionName = Span2.InnerText;
				}
				else if (Span1Text == "City")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					City = Span2.InnerText;
				}
				else if (Span1Text == "Postal Code")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					PostalCode = Span2.InnerText;
				}
				else if (Span1Text == "Coordinates")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					string Span2Text = Span2.InnerText;
					Span2Text = Span2Text.Trim(TrimCharacters);

					/* Span2Text:
					 * 
					 * 36.1833,-5.3667
					 * 50.4500,30.5233
					 * 35.6803,51.0193
					 * 48.3878,31.1803
					*/

					int IndexOfComma = Span2Text.IndexOf(',');
					if (IndexOfComma < 0)
					{
						continue;
					}

					string LatitudeAsString = Span2Text.Substring(0, IndexOfComma);

					// Должна быть и долгота
					if (IndexOfComma + 1 >= Span2Text.Length)
					{
						continue;
					}

					string LongitudeAsString = Span2Text.Substring(IndexOfComma + 1);

					float PreparedLatitude = 0;
					try
					{
						PreparedLatitude = float.Parse(LatitudeAsString, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						continue;
					}

					float PreparedLongitude = 0;
					try
					{
						PreparedLongitude = float.Parse(LongitudeAsString, CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
						continue;
					}

					Latitude = PreparedLatitude;
					Longitude = PreparedLongitude;
				}
			}

			UInt32? ASN = null;
			string ISP = null;

			// Считаем отсуцтвие этого блока некритичным
			HtmlNode DivConnection = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block connection-block']");
			if (DivConnection != null)
			{
				Ul = DivConnection.SelectSingleNode("./ul");
				if (Ul != null)
				{
					Lis = Ul.SelectNodes("./li");
					if (Lis != null)
					{
						foreach (HtmlNode Li in Lis)
						{
							HtmlNode Span1 = Li.SelectSingleNode("./span[1]");
							if (Span1 == null)
							{
								continue;
							}

							string Span1Text = Span1.InnerText;
							Span1Text = Span1Text.Trim(TrimCharacters);

							if (Span1Text == "ASN")
							{
								HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
								if (Span2 == null)
								{
									continue;
								}

								HtmlNode A = Span2.SelectSingleNode("./a");
								if (A == null)
								{
									continue;
								}

								string AText = A.InnerText;
								AText = AText.Trim(TrimCharacters);

								string ASNText = AText;
								ASNText = HttpUtility.HtmlDecode(ASNText);

								// AS9 
								if (ASNText.Length >= 3)
								{
									string First2Characters = ASNText.Substring(0, 2);

									// Если начинаецца с AS
									if (First2Characters == "AS")
									{
										string Numbers = ASNText.Substring(2);

										UInt32 PreparedASN = 0;
										bool formatException = false;
										try
										{
											PreparedASN = UInt32.Parse(Numbers);
										}
										catch (FormatException)
										{
											formatException = true;
										}

										if (!formatException)
										{
											ASN = PreparedASN;
										}
									}
								}
							}
							else if (Span1Text == "Organization")
							{
								HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
								if (Span2 == null)
								{
									continue;
								}

								ISP = Span2.InnerText;
							}
						}
					}
				}
			}

			string Domain = null;

			// Этого блока часто нет
			HtmlNode DivDomain = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block domain-block']");
			if (DivDomain != null)
			{
				Ul = DivDomain.SelectSingleNode("./ul");
				if (Ul != null)
				{
					HtmlNode Li = Ul.SelectSingleNode("./li");
					if (Li != null)
					{
						HtmlNode Span = Li.SelectSingleNode("./span");
						if (Span != null)
						{
							string SpanText = Span.InnerText;
							SpanText = SpanText.Trim(TrimCharacters);

							Domain = SpanText;
							Domain = HttpUtility.HtmlDecode(Domain);
						}
					}
				}
			}

			var IPv4Information = await
				(from ipv4information in dbContext.IPv4Informations
				 where ipv4information.Address == IPInfoWebResponse.Address &&
					   ipv4information.Source == Source.IPInfo
				 select ipv4information)
				.FirstOrDefaultAsync();

			if (IPv4Information == null)
			{
				IPv4Information = new Information();
				IPv4Information.Address = IPInfoWebResponse.Address;
				IPv4Information.Source = Source.IPInfo;
				dbContext.Entry(IPv4Information).State = EntityState.Added;
			}

			IPv4Information.ASN = ASN;
			await IPv4Information.SetISPAsync(dbContext, ISP);
			await IPv4Information.SetCountryCodeAsync(dbContext, CountryCode);
			await IPv4Information.SetCountryNameAsync(dbContext, CountryName);
			await IPv4Information.SetRegionNameAsync(dbContext, RegionName);
			await IPv4Information.SetCityAsync(dbContext, City);
			IPv4Information.Latitude = Latitude;
			IPv4Information.Longitude = Longitude;
			await IPv4Information.SetPostalCodeAsync(dbContext, PostalCode);

			IPv4Information.Domain = Domain;

			IPv4Information.RetrieveTime = DateTime.UtcNow.ToLocalTime();

			try
			{
				await dbContext.SaveChangesAsync();
			}
			catch (DbUpdateException DbUpdateException)
			{
				/* Поскольку потоков много и работают они параллельно,
				 * случаецца, что они одновременно обрабатывают один и тот же адрес.
				 * Эту ошибку пропускаем спокойно.
				*/
				bool Acceptable_AK_IPv4Informations_Address_Source_Violation = false;

				if (DbUpdateException.InnerException != null)
				{
					if (DbUpdateException.InnerException.Message != null)
					{
						if (DbUpdateException.InnerException.Message.IndexOf("Violation of UNIQUE KEY constraint 'AK_IPv4Informations_Address_Source'") >= 0)
						{
							Acceptable_AK_IPv4Informations_Address_Source_Violation = true;
						}
					}
				}

				if (!Acceptable_AK_IPv4Informations_Address_Source_Violation)
				{
					Message.WriteDbUpdateException("IPInfoWebCycle.ParseSingle", DbUpdateException);
					Message.WriteException("IPInfoWebCycle.ParseSingle", DbUpdateException);
					throw new Exception("DbUpdateException in IPInfoWebCycle.ParseSingle", DbUpdateException);
				}
			}

			IPv4Information.Detach(dbContext);
		}
	}
}
