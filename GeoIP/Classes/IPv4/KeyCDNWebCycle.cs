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
	public static class KeyCDNWebCycle
	{
		private static Timer Timer;

		private static Mutex AliveMutex = new Mutex();

		// Число получающих потоков и их мьютексы
		private const UInt64 RetrieveCount = 5;
		private static Mutex[] RetrieveMutexes = null;

		// Число парсящих потоков и их мьютексы
		private const UInt64 ParseCount = 10;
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
				Message.WriteException("KeyCDNWebCycle.AliveThread", Exception);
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
				Message.WriteException("KeyCDNWebCycle.RetrieveThread", Exception);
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
				Message.WriteException("KeyCDNWebCycle.ParseThread", Exception);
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
				await Message.WriteAsync("KeyCDNWebCycle.RetrieveCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало получения: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						/* Для более полного покрытия пространства адресов,
						 * будем выбирать случайные адреса, по которым не получены сведения
						 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
						 * уже полученные сведения сведениями из других источников,
						 * верни в вызов этой функции параметр Source.KeyCDN.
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
						const UInt32 Count = 20;

						/* Для более полного покрытия пространства адресов,
						 * будем выбирать случайные адреса, по которым не получены сведения
						 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
						 * уже полученные сведения сведениями из других источников,
						 * верни в вызов этой функции параметр Source.KeyCDN.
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
				Message.WriteDbUpdateException("KeyCDNWebCycle.RetrieveCycle", DbUpdateException);
				Message.WriteException("KeyCDNWebCycle.RetrieveCycle", DbUpdateException);
				throw new Exception("DbUpdateException in KeyCDNWebCycle.RetrieveCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("KeyCDNWebCycle.RetrieveCycle", Exception);
				throw new Exception("Exception in KeyCDNWebCycle.RetrieveCycle", Exception);
			}
		}

		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		private static async Task RetrieveSingle(ApplicationDbContext dbContext, UInt32 Address)
		{
			string AddressAsString = IPv4.Address.ToString(Address);

			string RequestString = "https://tools.keycdn.com/geo?host=" + AddressAsString;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "text/html");
			Request.Headers.Add("User-Agent", "HttpClient");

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

			HtmlNode DivGeoResult = HtmlDocument.DocumentNode.SelectSingleNode("//div[@id='geoResult']");
			if (DivGeoResult == null)
			{
				await Message.WriteAsync("KeyCDNWebCycle.RetrieveSingle", $"RequestString = {RequestString} - отсуцтвует 'div id='geoResult'.");
				return;
			}

			var KeyCDNWebResponse = new KeyCDNWebResponse();
			KeyCDNWebResponse.Address = Address;
			KeyCDNWebResponse.Response = DivGeoResult.InnerHtml;
			dbContext.Entry(KeyCDNWebResponse).State = EntityState.Added;

			await dbContext.SaveChangesAsync();

			dbContext.Entry(KeyCDNWebResponse).State = EntityState.Detached;
		}

		private static async Task ParseCycle(UInt64 Index)
		{
			try
			{
				DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
				await Message.WriteAsync("KeyCDNWebCycle.ParseCycle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Начало парсинга: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						var KeyCDNWebResponse = await
							(from ipv4keycdnwebresponse in dbContext.IPv4KeyCDNWebResponses
							 where ipv4keycdnwebresponse.Id % (Int64)ParseCount == (Int64)Index
							 select ipv4keycdnwebresponse)
							.FirstOrDefaultAsync();

						if (KeyCDNWebResponse == null)
						{
							Thread.Sleep(250);
							continue;
						}

						dbContext.Entry(KeyCDNWebResponse).State = EntityState.Detached;

						await ParseSingle(dbContext, KeyCDNWebResponse);

						dbContext.Entry(KeyCDNWebResponse).State = EntityState.Deleted;

						await dbContext.SaveChangesAsync();

						dbContext.Entry(KeyCDNWebResponse).State = EntityState.Detached;
					}
				}
			}
			catch (DbUpdateException DbUpdateException)
			{
				Message.WriteDbUpdateException("KeyCDNWebCycle.ParseCycle", DbUpdateException);
				Message.WriteException("KeyCDNWebCycle.ParseCycle", DbUpdateException);
				throw new Exception("DbUpdateException from KeyCDNWebCycle.ParseCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("KeyCDNWebCycle.ParseCycle", Exception);
				throw new Exception("Exception from KeyCDNWebCycle.ParseCycle", Exception);
			}
		}

		private static async Task ParseSingle(ApplicationDbContext dbContext, KeyCDNWebResponse KeyCDNWebResponse)
		{
			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(KeyCDNWebResponse.Response);

			HtmlNode Div1 = HtmlDocument.DocumentNode.SelectSingleNode("./div[1]");
			if (Div1 == null)
			{
				await Message.WriteAsync("KeyCDNWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {Address.ToString(KeyCDNWebResponse.Address)} - DivGeoResult - отсуцтвует вложенный div[1].");
				return;
			}

			HtmlNode DlLocation = Div1.SelectSingleNode("./dl[1]");
			if (DlLocation == null)
			{
				await Message.WriteAsync("KeyCDNWebCycle.ParseSingle", $"Thread {Thread.CurrentThread.ManagedThreadId}. Address = {Address.ToString(KeyCDNWebResponse.Address)} - DivGeoResult - Div1 - отсуцтвует вложенный DlLocation.");
				return;
			}

			string ContinentCode = null;
			string ContinentName = null;
			string CountryCode = null;
			string CountryName = null;
			string RegionCode = null;
			string RegionName = null;
			string City = null;
			string PostalCode = null;
			string TimeZone = null;
			float? Latitude = null;
			float? Longitude = null;

			UInt32 Index = 1;
			while (true)
			{
				HtmlNode Dt = DlLocation.SelectSingleNode($"./dt[{Index}]");
				if (Dt == null)
				{
					break;
				}

				HtmlNode Dd = DlLocation.SelectSingleNode($"./dd[{Index}]");
				if (Dd == null)
				{
					break;
				}

				string DtText = Dt.InnerText;
				DtText = DtText.Trim(TrimCharacters);

				string DdText = Dd.InnerText;

				if (DtText == "Continent")
				{
					bool ParsingSuccessful = false;

					int OpenBracketIndex = DdText.IndexOf("(");
					if (OpenBracketIndex >= 0)
					{
						int CloseBracketIndex = DdText.IndexOf(")");
						if (CloseBracketIndex > OpenBracketIndex)
						{
							string BetweenBrackets = DdText.Substring(OpenBracketIndex + 1, CloseBracketIndex - OpenBracketIndex - 1);
							if (BetweenBrackets.Length == 2)
							{
								ContinentCode = BetweenBrackets;
								ContinentName = DdText.Substring(0, OpenBracketIndex);
								ParsingSuccessful = true;
							}
						}
					}

					if (!ParsingSuccessful)
					{
						ContinentName = DdText;
					}
				}
				else if (DtText == "Country")
				{
					bool ParsingSuccessful = false;

					int OpenBracketIndex = DdText.IndexOf("(");
					if (OpenBracketIndex >= 0)
					{
						int CloseBracketIndex = DdText.IndexOf(")");
						if (CloseBracketIndex > OpenBracketIndex)
						{
							string BetweenBrackets = DdText.Substring(OpenBracketIndex + 1, CloseBracketIndex - OpenBracketIndex - 1);
							if (BetweenBrackets.Length == 2)
							{
								CountryCode = BetweenBrackets;
								CountryName = DdText.Substring(0, OpenBracketIndex);
								ParsingSuccessful = true;
							}
						}
					}

					if (!ParsingSuccessful)
					{
						CountryName = DdText;
					}
				}
				else if (DtText == "Region")
				{
					bool ParsingSuccessful = false;

					int OpenBracketIndex = DdText.IndexOf("(");
					if (OpenBracketIndex >= 0)
					{
						int CloseBracketIndex = DdText.IndexOf(")");
						if (CloseBracketIndex > OpenBracketIndex)
						{
							string BetweenBrackets = DdText.Substring(OpenBracketIndex + 1, CloseBracketIndex - OpenBracketIndex - 1);
							if (BetweenBrackets.Length == 2)
							{
								RegionCode = BetweenBrackets;
								RegionName = DdText.Substring(0, OpenBracketIndex);
								ParsingSuccessful = true;
							}
						}
					}

					if (!ParsingSuccessful)
					{
						RegionName = DdText;
					}
				}
				else if (DtText == "City")
				{
					City = DdText;
				}
				else if (DtText == "Postal code")
				{
					PostalCode = DdText;
				}
				else if (DtText == "Time")
				{
					bool ParsingSuccessful = false;

					int OpenBracketIndex = DdText.IndexOf("(");
					if (OpenBracketIndex >= 0)
					{
						int CloseBracketIndex = DdText.IndexOf(")");
						if (CloseBracketIndex > OpenBracketIndex)
						{
							string BetweenBrackets = DdText.Substring(OpenBracketIndex + 1, CloseBracketIndex - OpenBracketIndex - 1);
							if (BetweenBrackets.Length > 3)
							{
								TimeZone = BetweenBrackets;
								ParsingSuccessful = true;
							}
						}
					}

					if (!ParsingSuccessful)
					{
						TimeZone = DdText;
					}
				}
				else if (DtText == "Coordinates")
				{
					int IndexOfSlash = DdText.IndexOf("/");
					if (IndexOfSlash > 0)
					{
						string LatitudeAsString = DdText.Substring(0, IndexOfSlash);
						LatitudeAsString = LatitudeAsString.Trim(TrimCharacters);

						int IndexOfSpace = LatitudeAsString.IndexOf(" ");
						if (IndexOfSpace > 0)
						{
							LatitudeAsString = LatitudeAsString.Substring(0, IndexOfSpace);
							LatitudeAsString = LatitudeAsString.Trim(TrimCharacters);
							LatitudeAsString = HttpUtility.HtmlDecode(LatitudeAsString);

							bool formatException = false;

							float PreparedLatitude = 0;
							try
							{
								PreparedLatitude = float.Parse(LatitudeAsString, CultureInfo.InvariantCulture);
							}
							catch (FormatException)
							{
								formatException = true;
							}

							if (!formatException)
							{
								if (IndexOfSlash + 1 < DdText.Length)
								{
									string LongitudeAsString = DdText.Substring(IndexOfSlash + 1);
									LongitudeAsString = LongitudeAsString.Trim(TrimCharacters);

									IndexOfSpace = LongitudeAsString.IndexOf(" ");
									if (IndexOfSpace > 0)
									{
										LongitudeAsString = LongitudeAsString.Substring(0, IndexOfSpace);
										LongitudeAsString = LongitudeAsString.Trim(TrimCharacters);
										LongitudeAsString = HttpUtility.HtmlDecode(LongitudeAsString);

										float PreparedLongitude = 0;
										try
										{
											PreparedLongitude = float.Parse(LongitudeAsString, CultureInfo.InvariantCulture);
										}
										catch (FormatException)
										{
											formatException = true;
										}

										if (!formatException)
										{
											Latitude = PreparedLatitude;
											Longitude = PreparedLongitude;
										}
									}
								}
							}
						}
					}
				}

				Index++;
			}

			UInt32? ASN = null;
			string ISP = null;

			HtmlNode DlNetwork = Div1.SelectSingleNode("./dl[2]");
			if (DlNetwork != null)
			{
				Index = 1;
				while (true)
				{
					HtmlNode Dt = DlNetwork.SelectSingleNode($"./dt[{Index}]");
					if (Dt == null)
					{
						break;
					}

					HtmlNode Dd = DlNetwork.SelectSingleNode($"./dd[{Index}]");
					if (Dd == null)
					{
						break;
					}

					string DtText = Dt.InnerText;
					DtText = DtText.Trim(TrimCharacters);

					string DdText = Dd.InnerText;

					if (DtText == "ASN")
					{
						DdText = DdText.Trim(TrimCharacters);
						DdText = HttpUtility.HtmlDecode(DdText);

						UInt32 PreparedASN = 0;
						bool formatException = false;
						try
						{
							PreparedASN = UInt32.Parse(DdText);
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
					else if (DtText == "Provider")
					{
						ISP = DdText;
					}

					Index++;
				}
			}

			var IPv4Information = await
				(from ipv4information in dbContext.IPv4Informations
				 where ipv4information.Address == KeyCDNWebResponse.Address &&
					   ipv4information.Source == Source.KeyCDN
				 select ipv4information)
				.FirstOrDefaultAsync();

			if (IPv4Information == null)
			{
				IPv4Information = new Information();
				IPv4Information.Address = KeyCDNWebResponse.Address;
				IPv4Information.Source = Source.KeyCDN;
				dbContext.Entry(IPv4Information).State = EntityState.Added;
			}

			IPv4Information.ASN = ASN;

			await IPv4Information.SetISPAsync(dbContext, ISP);
			await IPv4Information.SetContinentCodeAsync(dbContext, ContinentCode);
			await IPv4Information.SetContinentNameAsync(dbContext, ContinentName);
			await IPv4Information.SetCountryCodeAsync(dbContext, CountryCode);
			await IPv4Information.SetCountryNameAsync(dbContext, CountryName);
			await IPv4Information.SetRegionCodeAsync(dbContext, RegionCode);
			await IPv4Information.SetRegionNameAsync(dbContext, RegionName);
			await IPv4Information.SetCityAsync(dbContext, City);
			await IPv4Information.SetPostalCodeAsync(dbContext, PostalCode);
			await IPv4Information.SetTimeZoneAsync(dbContext, TimeZone);
			IPv4Information.Latitude = Latitude;
			IPv4Information.Longitude = Longitude;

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
						if(DbUpdateException.InnerException.Message.IndexOf("Violation of UNIQUE KEY constraint 'AK_IPv4Informations_Address_Source'") >= 0)
						{
							Acceptable_AK_IPv4Informations_Address_Source_Violation = true;
						}
					}
				}

				if (!Acceptable_AK_IPv4Informations_Address_Source_Violation)
				{
					Message.WriteDbUpdateException("KeyCDNWebCycle.ParseSingle", DbUpdateException);
					Message.WriteException("KeyCDNWebCycle.ParseSingle", DbUpdateException);
					throw new Exception("DbUpdateException in KeyCDNWebCycle.ParseSingle", DbUpdateException);
				}
			}

			IPv4Information.Detach(dbContext);
		}
	}
}
