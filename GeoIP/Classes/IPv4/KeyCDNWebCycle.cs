//using System;
//using System.Collections.Generic;
//using System.Globalization;
//using System.Linq;
//using System.Net.Http;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Web;
//using GeoIP.Models;
//using GeoIP.Models.IPv4;
//using HtmlAgilityPack;
//using Microsoft.EntityFrameworkCore;

//namespace GeoIP.Classes.IPv4
//{
//	public static class KeyCDNWebCycle
//	{
//		// Число получающих потоков и их мьютексы
//		private const UInt64 RetrieveCount = 12;
//		private static Mutex[] RetrieveMutexes = null;

//		// Число парсящих потоков и их мьютексы
//		private const UInt64 ParseCount = 20;
//		private static Mutex[] ParseMutexes = null;

//		public static void Alive()
//		{
//			for (UInt64 Index = 0; Index < RetrieveCount; Index++)
//			{
//				Thread retrieveThread = new Thread(RetrieveThread);
//				retrieveThread.Start(Index);
//			}

//			for (UInt64 Index = 0; Index < ParseCount; Index++)
//			{
//				Thread parseThread = new Thread(ParseThread);
//				parseThread.Start(Index);
//			}
//		}

//		public static void Initialize()
//		{
//			RetrieveMutexes = new Mutex[RetrieveCount];
//			for (UInt64 Index = 0; Index < RetrieveCount; Index++)
//			{
//				RetrieveMutexes[Index] = new Mutex();
//			}

//			ParseMutexes = new Mutex[ParseCount];
//			for (UInt64 Index = 0; Index < ParseCount; Index++)
//			{
//				ParseMutexes[Index] = new Mutex();
//			}
//		}

//		private static void RetrieveThread(object Parameter)
//		{
//			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

//			UInt64 Index = (UInt64)Parameter;

//			if (!RetrieveMutexes[Index].WaitOne(0))
//			{
//				return;
//			}

//			try
//			{
//				Task Task = RetrieveCycle();
//				Task.Wait();
//			}
//			catch (Exception Exception)
//			{
//				Message.Write("KeyCDNWebCycle.RetrieveThread", $"Thread {Thread.CurrentThread.ManagedThreadId}. Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
//				if (Exception.InnerException != null)
//				{
//					Message.Write("KeyCDNWebCycle.RetrieveThread", $"Thread {Thread.CurrentThread.ManagedThreadId}. InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
//				}
//			}
//			finally
//			{
//				RetrieveMutexes[Index].ReleaseMutex();
//			}
//		}

//		private static void ParseThread(object Parameter)
//		{
//			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

//			UInt64 Index = (UInt64)Parameter;

//			if (!ParseMutexes[Index].WaitOne(0))
//			{
//				return;
//			}

//			try
//			{
//				Task Task = ParseCycle(Index);
//				Task.Wait();
//			}
//			catch (Exception Exception)
//			{
//				Message.Write("KeyCDNWebCycle.ParseThread", $"Thread {Thread.CurrentThread.ManagedThreadId}. Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
//				if (Exception.InnerException != null)
//				{
//					Message.Write("KeyCDNWebCycle.ParseThread", $"Thread {Thread.CurrentThread.ManagedThreadId}. InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
//				}
//			}
//			finally
//			{
//				ParseMutexes[Index].ReleaseMutex();
//			}
//		}

//		private static async Task RetrieveCycle()
//		{
//			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
//			await Message.WriteAsync("KeyCDNWebCycle.RetrieveCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало получения: {TimeBegin}");

//			while (true)
//			{
//				NetBlock NetBlock = await NetBlock.GetRandomAsync();
//				if (NetBlock == null)
//				{
//					await Message.WriteAsync("KeyCDNWebCycle.RetrieveCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. NetBlock == null");
//					continue;
//				}

//				/* Постоянные запросы к БД перегружают SQL сервер
//				 * Поэтому не запрашиваем количество НЕполученных,
//				 * а просто получаем какое-то постоянное количество
//				 * адресов для каждого случайного нетблока.
//				*/

//				for (UInt64 Index = 0; Index < 10; Index++)
//				{
//					/* Для более полного покрытия пространства адресов,
//					 * будем выбирать случайные адреса, по которым не получены сведения
//					 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
//					 * уже полученные сведения сведениями из других источников,
//					 * верни в вызов этой функции параметр Source.KeyCDN.
//					*/
//					UInt32? Address = await NetBlock.GetRandomNotRetrievedLightAsync();
//					if (Address == null)
//					{
//						break;
//					}

//					await RetrieveSingle((UInt32)Address);
//				}
//			}
//		}

//		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

//		private static async Task RetrieveSingle(UInt32 Address)
//		{
//			string AddressAsString = IPv4.Address.ToString(Address);

//			string RequestString = "https://tools.keycdn.com/geo?host=" + AddressAsString;

//			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
//			Request.Headers.Add("Accept", "text/html");
//			Request.Headers.Add("User-Agent", "HttpClient");

//			HttpClient Client = new HttpClient();

//			HttpResponseMessage Response = await Client.SendAsync(Request);

//			if (!Response.IsSuccessStatusCode)
//			{
//				await Message.WriteAsync("KeyCDNWebCycle.RetrieveSingle", $"Ошибка при выполнении запроса: StatusCode = {Response.StatusCode.ToString()}. RequestString = {RequestString}.");
//				return;
//			}

//			string Content = await Response.Content.ReadAsStringAsync();

//			HtmlDocument HtmlDocument = new HtmlDocument();
//			HtmlDocument.LoadHtml(Content);

//			HtmlNode SectionAddressDetailsSec = HtmlDocument.DocumentNode.SelectSingleNode("//section[@class='address-details-sec']");
//			if (SectionAddressDetailsSec == null)
//			{
//				await Message.WriteAsync("KeyCDNWebCycle.RetrieveSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. RequestString = {RequestString} - отсуцтвует 'section class='address-details-sec'.");
//				return;
//			}

//			using (ApplicationDbContext dbContext = new ApplicationDbContext())
//			{
//				var KeyCDNWebResponse = new Models.IPv4.Response.KeyCDNWebResponse();
//				KeyCDNWebResponse.Address = Address;
//				KeyCDNWebResponse.Response = SectionAddressDetailsSec.InnerHtml;
//				dbContext.Entry(KeyCDNWebResponse).State = EntityState.Added;

//				await dbContext.SaveChangesAsync();
//			}
//		}

//		private static async Task ParseCycle(UInt64 Index)
//		{
//			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
//			await Message.WriteAsync("KeyCDNWebCycle.ParseCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало парсинга: {TimeBegin}");

//			while (true)
//			{
//				Models.IPv4.Response.KeyCDNWebResponse KeyCDNWebResponse;
//				using (ApplicationDbContext dbContext = new ApplicationDbContext())
//				{
//					KeyCDNWebResponse = await
//						(from ipv4KeyCDNwebresponse in dbContext.IPv4KeyCDNWebResponses
//						 where ipv4KeyCDNwebresponse.Id % (Int64)ParseCount == (Int64)Index
//						 select ipv4KeyCDNwebresponse)
//						.FirstOrDefaultAsync();
//				}

//				if (KeyCDNWebResponse == null)
//				{
//					Thread.Sleep(400);
//					continue;
//				}

//				await ParseSingle(KeyCDNWebResponse);

//				using (ApplicationDbContext dbContext = new ApplicationDbContext())
//				{
//					dbContext.Entry(KeyCDNWebResponse).State = EntityState.Deleted;
//					await dbContext.SaveChangesAsync();
//				}
//			}
//		}

//		private static async Task ParseSingle(Models.IPv4.Response.KeyCDNWebResponse KeyCDNWebResponse)
//		{
//			HtmlDocument HtmlDocument = new HtmlDocument();
//			HtmlDocument.LoadHtml(KeyCDNWebResponse.Response);

//			HtmlNode DivLocation = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block location-block']");
//			if (DivLocation == null)
//			{
//				await Message.WriteAsync("KeyCDNWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {IPv4.Address.ToString(KeyCDNWebResponse.Address)} - отсуцтвует 'div class='address-block location-block'.");
//				return;
//			}

//			HtmlNode Ul = DivLocation.SelectSingleNode("./ul");
//			if (Ul == null)
//			{
//				await Message.WriteAsync("KeyCDNWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {IPv4.Address.ToString(KeyCDNWebResponse.Address)} - DivLocation - отсуцтвует Ul.");
//				return;
//			}

//			HtmlNodeCollection Lis = Ul.SelectNodes("./li");
//			if (Lis == null)
//			{
//				await Message.WriteAsync("KeyCDNWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {IPv4.Address.ToString(KeyCDNWebResponse.Address)} - DivLocation - Ul - отсуцтвуют li.");
//				return;
//			}

//			string CountryCode = null;
//			string CountryName = null;
//			string RegionName = null;
//			string City = null;
//			string PostalCode = null;
//			float? Latitude = null;
//			float? Longitude = null;

//			foreach (HtmlNode Li in Lis)
//			{
//				HtmlNode Span1 = Li.SelectSingleNode("./span[1]");
//				if (Span1 == null)
//				{
//					continue;
//				}

//				string Span1Text = Span1.InnerText;
//				Span1Text = Span1Text.Trim(TrimCharacters);

//				if (Span1Text == "Country")
//				{
//					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//					if (Span2 == null)
//					{
//						continue;
//					}

//					HtmlNode A = Span2.SelectSingleNode("./a");
//					if (A == null)
//					{
//						continue;
//					}

//					IEnumerable<string> Classes = A.GetClasses();
//					foreach (string Class in Classes)
//					{
//						if (Class == "flag")
//						{
//							continue;
//						}

//						// flag-ua
//						if (Class.Length != 7)
//						{
//							continue;
//						}

//						string Prefix = Class.Substring(0, 5);
//						if (Prefix != "flag-")
//						{
//							continue;
//						}

//						string Postfix = Class.Substring(5, 2);
//						Postfix = Postfix.ToUpper();

//						if (Country.IsCountryCodeCorrect(Postfix))
//						{
//							CountryCode = Postfix;
//							break;
//						}
//					}

//					CountryName = A.InnerText;
//				}
//				else if (Span1Text == "Region")
//				{
//					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//					if (Span2 == null)
//					{
//						continue;
//					}

//					RegionName = Span2.InnerText;
//				}
//				else if (Span1Text == "City")
//				{
//					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//					if (Span2 == null)
//					{
//						continue;
//					}

//					City = Span2.InnerText;
//				}
//				else if (Span1Text == "Postal Code")
//				{
//					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//					if (Span2 == null)
//					{
//						continue;
//					}

//					PostalCode = Span2.InnerText;
//				}
//				else if (Span1Text == "Coordinates")
//				{
//					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//					if (Span2 == null)
//					{
//						continue;
//					}

//					string Span2Text = Span2.InnerText;
//					Span2Text = Span2Text.Trim(TrimCharacters);

//					/* Span2Text:
//					 * 
//					 * 36.1833,-5.3667
//					 * 50.4500,30.5233
//					 * 35.6803,51.0193
//					 * 48.3878,31.1803
//					*/

//					int IndexOfComma = Span2Text.IndexOf(',');
//					if (IndexOfComma < 0)
//					{
//						continue;
//					}

//					string LatitudeAsString = Span2Text.Substring(0, IndexOfComma);

//					// Должна быть и долгота
//					if (IndexOfComma + 1 >= Span2Text.Length)
//					{
//						continue;
//					}

//					string LongitudeAsString = Span2Text.Substring(IndexOfComma + 1);

//					float PreparedLatitude = 0;
//					try
//					{
//						PreparedLatitude = float.Parse(LatitudeAsString, CultureInfo.InvariantCulture);
//					}
//					catch (FormatException)
//					{
//						continue;
//					}

//					float PreparedLongitude = 0;
//					try
//					{
//						PreparedLongitude = float.Parse(LongitudeAsString, CultureInfo.InvariantCulture);
//					}
//					catch (FormatException)
//					{
//						continue;
//					}

//					Latitude = PreparedLatitude;
//					Longitude = PreparedLongitude;
//				}
//			}

//			UInt32? ASN = null;
//			string ISP = null;

//			// Считаем отсуцтвие этого блока некритичным
//			HtmlNode DivConnection = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block connection-block']");
//			if (DivConnection != null)
//			{
//				Ul = DivConnection.SelectSingleNode("./ul");
//				if (Ul != null)
//				{
//					Lis = Ul.SelectNodes("./li");
//					if (Lis != null)
//					{
//						foreach (HtmlNode Li in Lis)
//						{
//							HtmlNode Span1 = Li.SelectSingleNode("./span[1]");
//							if (Span1 == null)
//							{
//								continue;
//							}

//							string Span1Text = Span1.InnerText;
//							Span1Text = Span1Text.Trim(TrimCharacters);

//							if (Span1Text == "ASN")
//							{
//								HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//								if (Span2 == null)
//								{
//									continue;
//								}

//								HtmlNode A = Span2.SelectSingleNode("./a");
//								if (A == null)
//								{
//									continue;
//								}

//								string AText = A.InnerText;
//								AText = AText.Trim(TrimCharacters);

//								string ASNText = AText;
//								ASNText = HttpUtility.HtmlDecode(ASNText);

//								// AS9 
//								if (ASNText.Length >= 3)
//								{
//									string First2Characters = ASNText.Substring(0, 2);

//									// Если начинаецца с AS
//									if (First2Characters == "AS")
//									{
//										string Numbers = ASNText.Substring(2);

//										UInt32 PreparedASN = 0;
//										bool formatException = false;
//										try
//										{
//											PreparedASN = UInt32.Parse(Numbers);
//										}
//										catch (FormatException)
//										{
//											formatException = true;
//										}

//										if (!formatException)
//										{
//											ASN = PreparedASN;
//										}
//									}
//								}
//							}
//							else if (Span1Text == "Organization")
//							{
//								HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
//								if (Span2 == null)
//								{
//									continue;
//								}

//								ISP = Span2.InnerText;
//							}
//						}
//					}
//				}
//			}

//			string Domain = null;

//			// Этого блока часто нет
//			HtmlNode DivDomain = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block domain-block']");
//			if (DivDomain != null)
//			{
//				Ul = DivDomain.SelectSingleNode("./ul");
//				if (Ul != null)
//				{
//					HtmlNode Li = Ul.SelectSingleNode("./li");
//					if (Li != null)
//					{
//						HtmlNode Span = Li.SelectSingleNode("./span");
//						if (Span != null)
//						{
//							string SpanText = Span.InnerText;
//							SpanText = SpanText.Trim(TrimCharacters);

//							Domain = SpanText;
//							Domain = HttpUtility.HtmlDecode(Domain);
//						}
//					}
//				}
//			}

//			using (ApplicationDbContext dbContext = new ApplicationDbContext())
//			{
//				var IPv4Information = await
//					(from ipv4information in dbContext.IPv4Informations
//					 where ipv4information.Address == KeyCDNWebResponse.Address &&
//						   ipv4information.Source == Source.KeyCDN
//					 select ipv4information)
//					.FirstOrDefaultAsync();

//				if (IPv4Information == null)
//				{
//					IPv4Information = new Information();
//					IPv4Information.Address = KeyCDNWebResponse.Address;
//					IPv4Information.Source = Source.KeyCDN;
//					dbContext.Entry(IPv4Information).State = EntityState.Added;
//				}

//				IPv4Information.ASN = ASN;
//				await IPv4Information.SetISPAsync(dbContext, ISP);
//				await IPv4Information.SetCountryCodeAsync(dbContext, CountryCode);
//				await IPv4Information.SetCountryNameAsync(dbContext, CountryName);
//				await IPv4Information.SetRegionNameAsync(dbContext, RegionName);
//				await IPv4Information.SetCityAsync(dbContext, City);
//				IPv4Information.Latitude = Latitude;
//				IPv4Information.Longitude = Longitude;
//				await IPv4Information.SetPostalCodeAsync(dbContext, PostalCode);

//				IPv4Information.Domain = Domain;

//				IPv4Information.RetrieveTime = DateTime.UtcNow.ToLocalTime();

//				await dbContext.SaveChangesAsync();
//			}
//		}
//	}
//}
