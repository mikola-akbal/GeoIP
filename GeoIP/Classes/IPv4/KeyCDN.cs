using GeoIP.Models;
using GeoIP.Models.IPv4;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using System.Web;
using System.Globalization;

namespace GeoIP.Classes.IPv4
{
	public static class KeyCDN
	{
		public static async Task RetrieveAPICycle()
		{
			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
			await Message.WriteAsync("KeyCDN.RetrieveAPICycle", $"Начало получения: {TimeBegin}");

			Random Random = new Random((int)DateTime.UtcNow.Ticks);

			while (true)
			{
				NetBlock NetBlock = await NetBlock.GetRandomAsync();
				if (NetBlock == null)
				{
					await Message.WriteAsync("KeyCDN.RetrieveAPICycle", "NetBlock == null");
					continue;
				}

				/* Для более полного покрытия пространства адресов,
				 * будем выбирать случайные адреса, по которым не получены сведения
				 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
				 * уже полученные сведения сведениями из других источников,
				 * верни в вызов этой функции параметр Source.KeyCDN.
				*/
				UInt64 NotRetrievedCount = await NetBlock.NotRetrievedCountAsync();

				// Некоторое количество адресов в зависимости от объёма неполученных
				UInt32 Count;
				if (NotRetrievedCount <= 1)
				{
					Count = 1;
				}
				else if (NotRetrievedCount <= 5)
				{
					Count = 2;
				}
				else if (NotRetrievedCount <= 10)
				{
					Count = 3;
				}
				else if (NotRetrievedCount <= 20)
				{
					Count = 4;
				}
				else if (NotRetrievedCount <= 50)
				{
					Count = 7;
				}
				else
				{
					Count = 10;
				}

				for (UInt32 Index = 0; Index < Count; Index++)
				{
					/* Для более полного покрытия пространства адресов,
					 * будем выбирать случайные адреса, по которым не получены сведения
					 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
					 * уже полученные сведения сведениями из других источников,
					 * верни в вызов этой функции параметр Source.KeyCDN.
					*/
					UInt32? Address = await NetBlock.GetRandomNotRetrievedAsync();
					if (Address == null)
					{
						break;
					}

					await RetrieveAPISingle((UInt32)Address);
				}
			}
		}

		/* Ответ в JSON формате, возвращаемый KeyCDN
		 * https://tools.keycdn.com/geo.json?host=8.8.8.8

		{
			"status":"success",
			"description":"Data successfully received.",
			"data":
			{
				"geo":
				{
					"host":"185.1.16.0",
					"ip":"185.1.16.0",
					"rdns":"185.1.16.0",
					"asn":57981,
					"isp":"FOP Kachanovskiy Sergey Sergeevich",
					"country_name":"Ukraine",
					"country_code":"UA",
					"region_name":"Odesa",
					"region_code":"51",
					"city":"Odesa",
					"postal_code":"65123",
					"continent_name":"Europe",
					"continent_code":"EU",
					"latitude":50.45,
					"longitude":30.5233,
					"metro_code":null,
					"timezone":"Europe\/Kiev",
					"datetime":"2019-07-22 19:23:29"
				}
			}
		}

		 * Класс, соотвецтвующий этому JSON ответу - для автоматического парсинга
		 * 
		*/
		private class APIResponse
		{
			public string status { get; set; }
			public string description { get; set; }

			public class data_
			{
				public class geo_
				{
					public string host { get; set; }
					public string ip { get; set; }
					public string rdns { get; set; }
					public string asn { get; set; }
					public string isp { get; set; }
					public string country_name { get; set; }
					public string country_code { get; set; }
					public string region_name { get; set; }
					public string region_code { get; set; }
					public string city { get; set; }
					public string postal_code { get; set; }
					public string continent_name { get; set; }
					public string continent_code { get; set; }
					public float? latitude { get; set; }
					public float? longitude { get; set; }
					public string metro_code { get; set; }
					public string timezone { get; set; }
					public string datetime { get; set; }
				}

				public geo_ geo { get; set; }
			}

			public data_ data { get; set; }
		}

		/* Время последнего обращения к API KeyCDN
		 * В документации указано не более 3 запросов в секунду
		*/
		private static DateTime LastCallToAPI = DateTime.MinValue;

		private static async Task RetrieveAPISingle(UInt32 Address)
		{
			string AddressAsString = IPv4.Address.ToString(Address);

			string RequestString = "https://tools.keycdn.com/geo.json?host=" + AddressAsString;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "application/json");
			Request.Headers.Add("User-Agent", "HttpClient");

			HttpClient Client = new HttpClient();

			// Не больше 3 запросов в секунду
			TimeSpan TimeSinceLastCall = DateTime.UtcNow.ToLocalTime() - LastCallToAPI;
			if (TimeSinceLastCall.TotalMilliseconds < 334)
			{
				Thread.Sleep(335 - (int)TimeSinceLastCall.TotalMilliseconds);
			}

			HttpResponseMessage Response = await Client.SendAsync(Request);

			LastCallToAPI = DateTime.UtcNow.ToLocalTime();

			if (!Response.IsSuccessStatusCode)
			{
				await Message.WriteAsync("KeyCDN.RetrieveAPISingle", $"Ошибка при выполнении запроса: StatusCode = {Response.StatusCode.ToString()}. RequestString = {RequestString}.");
				return;
			}

			APIResponse Result = await Response.Content.ReadAsAsync<APIResponse>();

			if (Result.status == null)
			{
				return;
			}

			if (Result.status != "success")
			{
				return;
			}

			if (Result.data == null)
			{
				return;
			}

			if (Result.data.geo == null)
			{
				return;
			}

			if (Result.data.geo.ip == null)
			{
				return;
			}

			if (Result.data.geo.ip != AddressAsString)
			{
				return;
			}

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var IPv4Information = await
					(from ipv4information in dbContext.IPv4Informations
					 where ipv4information.Address == Address &&
						   ipv4information.Source == Source.KeyCDN
					 select ipv4information)
					.FirstOrDefaultAsync();

				if (IPv4Information == null)
				{
					IPv4Information = new Models.IPv4.Information();
					IPv4Information.Address = Address;
					IPv4Information.Source = Source.KeyCDN;
					dbContext.Entry(IPv4Information).State = EntityState.Added;
				}

				/* В KeyCDN API, ASN - это просто число
				 * И это хорошо :)
				*/
				if (Result.data.geo.asn != null)
				{
					if (Result.data.geo.asn.Length > 0)
					{
						UInt32 PreparedASN = 0;
						bool formatException = false;
						try
						{
							PreparedASN = UInt32.Parse(Result.data.geo.asn);
						}
						catch (FormatException)
						{
							formatException = true;
						}

						if (!formatException)
						{
							IPv4Information.ASN = PreparedASN;
						}
					}
				}

				await IPv4Information.SetISPAsync(dbContext, Result.data.geo.isp);
				await IPv4Information.SetContinentCodeAsync(dbContext, Result.data.geo.continent_code);
				await IPv4Information.SetContinentNameAsync(dbContext, Result.data.geo.continent_name);
				await IPv4Information.SetCountryCodeAsync(dbContext, Result.data.geo.country_code);
				await IPv4Information.SetCountryNameAsync(dbContext, Result.data.geo.country_name);
				await IPv4Information.SetRegionCodeAsync(dbContext, Result.data.geo.region_code);
				await IPv4Information.SetRegionNameAsync(dbContext, Result.data.geo.region_name);
				await IPv4Information.SetCityAsync(dbContext, Result.data.geo.city);
				await IPv4Information.SetPostalCodeAsync(dbContext, Result.data.geo.postal_code);
				IPv4Information.Latitude = Result.data.geo.latitude;
				IPv4Information.Longitude = Result.data.geo.longitude;
				await IPv4Information.SetTimeZoneAsync(dbContext, Result.data.geo.timezone);

				IPv4Information.RetrieveTime = DateTime.UtcNow.ToLocalTime();

				await dbContext.SaveChangesAsync();
			}
		}

		public static async Task RetrieveWebCycle()
		{
			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
			await Message.WriteAsync("KeyCDN.RetrieveWebCycle", $"Начало получения: {TimeBegin}");

			Random Random = new Random((int)DateTime.UtcNow.Ticks);

			while (true)
			{
				NetBlock NetBlock = await NetBlock.GetRandomAsync();
				if (NetBlock == null)
				{
					await Message.WriteAsync("KeyCDN.RetrieveWebCycle", "NetBlock == null");
					continue;
				}

				/* Для более полного покрытия пространства адресов,
				 * будем выбирать случайные адреса, по которым не получены сведения
				 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
				 * уже полученные сведения сведениями из других источников,
				 * верни в вызов этой функции параметр Source.KeyCDN.
				*/
				UInt64 NotRetrievedCount = await NetBlock.NotRetrievedCountAsync();

				// Некоторое количество адресов в зависимости от объёма неполученных
				UInt32 Count;
				if (NotRetrievedCount <= 1)
				{
					Count = 1;
				}
				else if (NotRetrievedCount <= 5)
				{
					Count = 2;
				}
				else if (NotRetrievedCount <= 10)
				{
					Count = 3;
				}
				else if (NotRetrievedCount <= 20)
				{
					Count = 4;
				}
				else if (NotRetrievedCount <= 50)
				{
					Count = 7;
				}
				else
				{
					Count = 10;
				}

				for (UInt32 Index = 0; Index < Count; Index++)
				{
					/* Для более полного покрытия пространства адресов,
					 * будем выбирать случайные адреса, по которым не получены сведения
					 * ИЗ ЛЮБОГО источника. В дальнейшем, если понадобицца дополнить
					 * уже полученные сведения сведениями из других источников,
					 * верни в вызов этой функции параметр Source.KeyCDN.
					*/
					UInt32? Address = await NetBlock.GetRandomNotRetrievedAsync();
					if (Address == null)
					{
						break;
					}

					await RetrieveWebSingle((UInt32)Address);
				}
			}
		}

		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		private static async Task RetrieveWebSingle(UInt32 Address)
		{
			string AddressAsString = IPv4.Address.ToString(Address);

			string RequestString = "https://tools.keycdn.com/geo?host=" + AddressAsString;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "text/html");
			Request.Headers.Add("User-Agent", "HttpClient");

			HttpClient Client = new HttpClient();

			HttpResponseMessage Response = await Client.SendAsync(Request);

			if (!Response.IsSuccessStatusCode)
			{
				await Message.WriteAsync("KeyCDN.RetrieveWebSingle", $"Ошибка при выполнении запроса: StatusCode = {Response.StatusCode.ToString()}. RequestString = {RequestString}.");
				return;
			}

			string Content = await Response.Content.ReadAsStringAsync();

			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(Content);

			HtmlNode DivGeoResult = HtmlDocument.DocumentNode.SelectSingleNode("//div[@id='geoResult']");
			if (DivGeoResult == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - отсуцтвует 'div id='geoResult'.");
				return;
			}

			HtmlNode Div = DivGeoResult.SelectSingleNode("./div[1]");
			if (Div == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - DivGeoResult - отсуцтвует вложенный div.");
				return;
			}

			HtmlNode DlLocation = Div.SelectSingleNode("./dl[1]");
			if (DlLocation == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - DivGeoResult - Div - отсуцтвует вложенный DlLocation.");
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

			HtmlNode DlNetwork = Div.SelectSingleNode("./dl[2]");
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

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var IPv4Information = await
					(from ipv4information in dbContext.IPv4Informations
					 where ipv4information.Address == Address &&
						   ipv4information.Source == Source.KeyCDN
					 select ipv4information)
					.FirstOrDefaultAsync();

				if (IPv4Information == null)
				{
					IPv4Information = new Models.IPv4.Information();
					IPv4Information.Address = Address;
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

				await dbContext.SaveChangesAsync();
			}
		}
	}
}
