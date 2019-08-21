using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using GeoIP.Models;
using GeoIP.Models.IPv4;
using GeoIP.Models.IPv4.Response;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GeoIP.Classes.IPv4
{
	public static class KeyCDNAPICycle
	{
		private static Timer Timer;

		private static Mutex AliveMutex = new Mutex();
		private static Mutex RetrieveMutex = new Mutex();
		private static Mutex ParseMutex = new Mutex();

		public static void Run()
		{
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
					if (RetrieveMutex.WaitOne(0))
					{
						RetrieveMutex.ReleaseMutex();

						Thread retrieveThread = new Thread(RetrieveThread);
						retrieveThread.Start();
					}

					if (ParseMutex.WaitOne(0))
					{
						ParseMutex.ReleaseMutex();

						Thread parseThread = new Thread(ParseThread);
						parseThread.Start();
					}

					Thread.Sleep(15 * 1000);
				}
			}
			catch (Exception Exception)
			{
				Message.WriteException("KeyCDNAPICycle.AliveThread", Exception);
			}
			finally
			{
				AliveMutex.ReleaseMutex();
			}
		}

		private static void RetrieveThread()
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (!RetrieveMutex.WaitOne(0))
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
				Message.WriteException("KeyCDNAPICycle.RetrieveThread", Exception);
			}
			finally
			{
				RetrieveMutex.ReleaseMutex();
			}
		}

		private static void ParseThread()
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (!ParseMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = ParseCycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.WriteException("KeyCDNAPICycle.ParseThread", Exception);
			}
			finally
			{
				ParseMutex.ReleaseMutex();
			}
		}

		private static async Task RetrieveCycle()
		{
			try
			{
				DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
				await Message.WriteAsync("KeyCDNAPICycle.RetrieveCycle", $"Начало получения: {TimeBegin}");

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
						const UInt32 Count = 10;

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
				Message.WriteDbUpdateException("KeyCDNAPICycle.RetrieveCycle", DbUpdateException);
				Message.WriteException("KeyCDNAPICycle.RetrieveCycle", DbUpdateException);
				throw new Exception("DbUpdateException in KeyCDNAPICycle.RetrieveCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("KeyCDNAPICycle.RetrieveCycle", Exception);
				throw new Exception("Exception in KeyCDNAPICycle.RetrieveCycle", Exception);
			}
		}

		/* Время последнего обращения к API KeyCDN
		 * В документации указано не более 3 запросов в секунду
		*/
		private static DateTime LastCallToAPI = DateTime.MinValue;

		private static async Task RetrieveSingle(ApplicationDbContext dbContext, UInt32 Address)
		{
			string AddressAsString = IPv4.Address.ToString(Address);

			string RequestString = "https://tools.keycdn.com/geo.json?host=" + AddressAsString;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "application/json");
			Request.Headers.Add("User-Agent", "HttpClient");

			// Не больше 3 запросов в секунду
			TimeSpan TimeSinceLastCall = DateTime.UtcNow.ToLocalTime() - LastCallToAPI;
			if (TimeSinceLastCall.TotalMilliseconds < 334)
			{
				Thread.Sleep(335 - (int)TimeSinceLastCall.TotalMilliseconds);
			}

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
			finally
			{
				LastCallToAPI = DateTime.UtcNow.ToLocalTime();
			}

			if (!Response.IsSuccessStatusCode)
			{
				await Message.WriteAsync("KeyCDNAPICycle.RetrieveSingle", $"Ошибка при выполнении запроса: StatusCode = {Response.StatusCode.ToString()}. RequestString = {RequestString}.");
				return;
			}

			string Content = await Response.Content.ReadAsStringAsync();

			var KeyCDNAPIResponse = new KeyCDNAPIResponse();
			KeyCDNAPIResponse.Address = Address;
			KeyCDNAPIResponse.Response = Content;
			dbContext.Entry(KeyCDNAPIResponse).State = EntityState.Added;

			await dbContext.SaveChangesAsync();

			dbContext.Entry(KeyCDNAPIResponse).State = EntityState.Detached;
		}

		private static async Task ParseCycle()
		{
			DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
			await Message.WriteAsync("KeyCDNAPICycle.ParseCycle", $"Начало парсинга: {TimeBegin}");

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				while (true)
				{
					var KeyCDNAPIResponse = await
						(from ipv4keycdnapiresponse in dbContext.IPv4KeyCDNAPIResponses
						 select ipv4keycdnapiresponse)
						.FirstOrDefaultAsync();

					if (KeyCDNAPIResponse == null)
					{
						Thread.Sleep(333);
						continue;
					}

					dbContext.Entry(KeyCDNAPIResponse).State = EntityState.Detached;

					await ParseSingle(dbContext, KeyCDNAPIResponse);

					dbContext.Entry(KeyCDNAPIResponse).State = EntityState.Deleted;

					await dbContext.SaveChangesAsync();

					dbContext.Entry(KeyCDNAPIResponse).State = EntityState.Detached;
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
					//public string host { get; set; }
					public string ip { get; set; }
					//public string rdns { get; set; }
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
					//public string metro_code { get; set; }
					public string timezone { get; set; }
					//public string datetime { get; set; }
				}

				public geo_ geo { get; set; }
			}

			public data_ data { get; set; }
		}

		private static async Task ParseSingle(ApplicationDbContext dbContext, KeyCDNAPIResponse KeyCDNAPIResponse)
		{
			APIResponse Result = JsonConvert.DeserializeObject<APIResponse>(KeyCDNAPIResponse.Response);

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

			string AddressAsString = Address.ToString(KeyCDNAPIResponse.Address);

			if (Result.data.geo.ip != AddressAsString)
			{
				return;
			}

			var IPv4Information = await
				(from ipv4information in dbContext.IPv4Informations
				 where ipv4information.Address == KeyCDNAPIResponse.Address &&
					   ipv4information.Source == Source.KeyCDN
				 select ipv4information)
				.FirstOrDefaultAsync();

			if (IPv4Information == null)
			{
				IPv4Information = new Information();
				IPv4Information.Address = KeyCDNAPIResponse.Address;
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
					Message.WriteDbUpdateException("KeyCDNAPICycle.ParseSingle", DbUpdateException);
					Message.WriteException("KeyCDNAPICycle.ParseSingle", DbUpdateException);
					throw new Exception("DbUpdateException in KeyCDNAPICycle.ParseSingle", DbUpdateException);
				}
			}

			IPv4Information.Detach(dbContext);
		}
	}
}
