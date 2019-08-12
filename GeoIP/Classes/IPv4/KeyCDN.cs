using GeoIP.Models;
using GeoIP.Models.IPv4;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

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

		public static async Task RetrieveAPISingle(UInt32 Address)
		{
			string AddressAsString = IPv4.Address.ToString(Address);

			string RequestString = "https://tools.keycdn.com/geo.json?host=" + AddressAsString;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "application/json");
			Request.Headers.Add("User-Agent", "System.Net.Http.HttpClient");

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
	}
}
