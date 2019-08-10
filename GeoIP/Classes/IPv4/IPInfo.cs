using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using GeoIP.Models;
using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;

namespace GeoIP.Classes.IPv4
{
	public static class IPInfo
	{
		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		public static async Task RetrieveWebSingle(UInt32 Address)
		{
			string RequestString = "https://ipinfo.io/" + IPv4.Address.ToString(Address);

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

			if (!Response.IsSuccessStatusCode)
			{
				return;
			}

			string Content = await Response.Content.ReadAsStringAsync();

			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(Content);

			HtmlNode DivLocation = HtmlDocument.DocumentNode.SelectSingleNode("//div[@class='address-block location-block']");
			if (DivLocation == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - отсуцтвует 'div class='address-block location-block'.");
				return;
			}

			HtmlNode Ul = DivLocation.SelectSingleNode("./ul");
			if (Ul == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - DivLocation - отсуцтвует Ul.");
				return;
			}

			HtmlNodeCollection Lis = Ul.SelectNodes("./li");
			if (Lis == null)
			{
				await Message.WriteAsync("IPInfo.RetrieveWebSingle", $"RequestString = {RequestString} - DivLocation - Ul - отсуцтвуют li.");
				return;
			}

			string City = null;
			string RegionName = null;
			string PostalCode = null;
			float? Latitude = null;
			float? Longitude = null;
			string CountryCode = null;
			string CountryName = null;

			foreach (HtmlNode Li in Lis)
			{
				HtmlNode Span1 = Li.SelectSingleNode("./span[1]");
				if (Span1 == null)
				{
					continue;
				}

				string Span1Text = Span1.InnerText;
				Span1Text = Span1Text.Trim(TrimCharacters);

				if (Span1Text == "City")
				{
					HtmlNode Span2 = Li.SelectSingleNode("./span[2]");
					if (Span2 == null)
					{
						continue;
					}

					City = Span2.InnerText;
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
				else if (Span1Text == "Country")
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

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var IPv4Information = await
					(from ipv4information in dbContext.IPv4Informations
					 where ipv4information.Address == Address &&
						   ipv4information.Source == Source.IPInfo
					 select ipv4information)
					.FirstOrDefaultAsync();

				if (IPv4Information == null)
				{
					IPv4Information = new Models.IPv4.Information();
					IPv4Information.Address = Address;
					IPv4Information.Source = Source.IPInfo;
					dbContext.Entry(IPv4Information).State = EntityState.Added;
				}

				await IPv4Information.SetCityAsync(City);
				await IPv4Information.SetRegionNameAsync(RegionName);
				await IPv4Information.SetPostalCodeAsync(PostalCode);
				IPv4Information.Latitude = Latitude;
				IPv4Information.Longitude = Longitude;
				await IPv4Information.SetCountryCodeAsync(CountryCode);
				await IPv4Information.SetCountryNameAsync(CountryName);

				IPv4Information.ASN = ASN;
				await IPv4Information.SetISPAsync(ISP);

				IPv4Information.Domain = Domain;

				IPv4Information.RetrieveTime = DateTime.UtcNow.ToLocalTime();

				await dbContext.SaveChangesAsync();
			}
		}
	}
}
