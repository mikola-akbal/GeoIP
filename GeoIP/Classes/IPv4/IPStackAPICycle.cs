using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using GeoIP.Models;
using GeoIP.Models.IPv4;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GeoIP.Classes.IPv4
{
	public static class IPStackAPICycle
	{
		private static bool CycleRun = false;

		private static bool Exit = false;

		private static ManualResetEvent SleepEvent = new ManualResetEvent(false);

		private static Timer Timer = null;

		private static Mutex AliveMutex = new Mutex();

		private const string APIKey = "30acba0fc02dc2fcaef35bc88e0d5e63";

		// Число получающих потоков и их мьютексы
		private const UInt64 RetrieveCount = 20; 
		private static Mutex[] RetrieveMutexes = CreateRetrieveMutexes();

		// Число парсящих потоков и их мьютексы
		private const UInt64 ParseCount = 40;
		private static Mutex[] ParseMutexes = CreateParseMutexes();

		private static Mutex[] CreateRetrieveMutexes()
		{
			Mutex[] Result = new Mutex[RetrieveCount];
			for (UInt64 Index = 0; Index < RetrieveCount; Index++)
			{
				Result[Index] = new Mutex();
			}

			return Result;
		}

		private static Mutex[] CreateParseMutexes()
		{
			Mutex[] Result = new Mutex[ParseCount];
			for (UInt64 Index = 0; Index < ParseCount; Index++)
			{
				Result[Index] = new Mutex();
			}

			return Result;
		}

		public static void Run()
		{
			if (CycleRun)
			{
				return;
			}

			Exit = false;
			SleepEvent.Reset();

			Timer = new Timer(AliveThread, null, TimeSpan.Zero, TimeSpan.FromSeconds(15 * 60));

			CycleRun = true;
		}

		public static void Stop()
		{
			if (!CycleRun)
			{
				return;
			}

			Exit = true;
			SleepEvent.Set();

			Timer.Dispose();
			Timer = null;

			CycleRun = false;
		}

		private static void AliveThread(object State)
		{
			Thread.CurrentThread.IsBackground = true;
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (Exit)
			{
				return;
			}

			if (!AliveMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				while (true)
				{
					if (Exit)
					{
						return;
					}

					for (UInt64 Index = 0; Index < RetrieveCount; Index++)
					{
						if (Exit)
						{
							return;
						}

						if (RetrieveMutexes[Index].WaitOne(0))
						{
							RetrieveMutexes[Index].ReleaseMutex();

							Thread retrieveThread = new Thread(RetrieveThread);
							retrieveThread.Start(Index);
						}
					}

					for (UInt64 Index = 0; Index < ParseCount; Index++)
					{
						if (Exit)
						{
							return;
						}

						if (ParseMutexes[Index].WaitOne(0))
						{
							ParseMutexes[Index].ReleaseMutex();

							Thread parseThread = new Thread(ParseThread);
							parseThread.Start(Index);
						}
					}

					if (Exit)
					{
						return;
					}

					SleepEvent.WaitOne(15 * 1000);
				}
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPStackAPICycle.AliveThread", Exception);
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
				Message.WriteException("IPStackAPICycle.RetrieveThread", Exception);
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
				Task Task = ParseCycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPStackAPICycle.ParseThread", Exception);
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
				Message.Write("IPStackAPICycle.RetrieveCycle", $"Начало получения: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						if (Exit)
						{
							break;
						}

						if (IPStackAPIResponse.Count() > ParseCount * 10)
						{
							Thread.Sleep(100);
							continue;
						}

						NetBlock NetBlock = await NetBlock.GetRandomNotCompletedNetBlockAsync(dbContext, Source.IPStack);

						if (Exit)
						{
							break;
						}

						if (NetBlock == null)
						{
							continue;
						}

						/* Постоянные запросы к БД перегружают SQL сервер
						 * Поэтому не запрашиваем количество НЕполученных,
						 * а просто получаем какое-то постоянное количество
						 * адресов для каждого случайного нетблока.
						*/
						const UInt32 Count = 1;

						List<UInt32> Addresses = await NetBlock.GetRandomNotRetrievedAddressesAsync(dbContext, Count, Source.IPStack);

						if (Exit)
						{
							break;
						}

						foreach (UInt32 Address in Addresses)
						{
							await RetrieveSingle(Address);

							if (Exit)
							{
								break;
							}
						}
					}
				}
			}
			catch (DbUpdateException DbUpdateException)
			{
				Message.WriteDbUpdateException("IPStackAPICycle.RetrieveCycle", DbUpdateException);
				Message.WriteException("IPStackAPICycle.RetrieveCycle", DbUpdateException);
				throw new Exception("DbUpdateException in IPStackAPICycle.RetrieveCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPStackAPICycle.RetrieveCycle", Exception);
				throw new Exception("Exception in IPStackAPICycle.RetrieveCycle", Exception);
			}
		}

		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n' };

		private static async Task RetrieveSingle(UInt32 Address)
		{
			string RequestString = "http://api.ipstack.com/" + IPv4.Address.ToString(Address) + "?access_key=" + APIKey;

			HttpRequestMessage Request = new HttpRequestMessage(HttpMethod.Get, RequestString);
			Request.Headers.Add("Accept", "application/json");
			Request.Headers.Add("User-Agent", "HttpClient");

			HttpResponseMessage Response = null;
			try
			{
				Response = await HttpClient.SendAsync(Request);
			}
			catch (HttpRequestException)
			{
				Message.Write("IPStackAPICycle.RetrieveSingle", $"HttpRequestException");
				return;
			}

			if (Exit)
			{
				return;
			}

			if (!Response.IsSuccessStatusCode)
			{
				Message.Write("IPStackAPICycle.RetrieveSingle", $"Ошибка при выполнении запроса: StatusCode = {Response.StatusCode.ToString()}. RequestString = {RequestString}.");
				return;
			}

			string Content = await Response.Content.ReadAsStringAsync();

			IPStackAPIResponse.Save(Address, Content);
		}

		private static async Task ParseCycle()
		{
			try
			{
				DateTime TimeBegin = DateTime.UtcNow.ToLocalTime();
				Message.Write("IPStackAPICycle.ParseCycle", $"Начало парсинга: {TimeBegin}");

				using (ApplicationDbContext dbContext = new ApplicationDbContext())
				{
					while (true)
					{
						if (Exit)
						{
							break;
						}

						var IPStackAPIResponse = IPv4.IPStackAPIResponse.Retrieve();

						if (Exit)
						{
							break;
						}

						if (IPStackAPIResponse == null)
						{
							Thread.Sleep(250);
							continue;
						}

						await ParseSingle(dbContext, IPStackAPIResponse);
					}
				}
			}
			catch (DbUpdateException DbUpdateException)
			{
				Message.WriteDbUpdateException("IPStackAPICycle.ParseCycle", DbUpdateException);
				Message.WriteException("IPStackAPICycle.ParseCycle", DbUpdateException);
				throw new Exception("DbUpdateException in IPStackAPICycle.ParseCycle", DbUpdateException);
			}
			catch (Exception Exception)
			{
				Message.WriteException("IPStackAPICycle.ParseCycle", Exception);
				throw new Exception("Exception in IPStackAPICycle.ParseCycle", Exception);
			}
		}

		/*

		http://api.ipstack.com/134.201.250.155?access_key=7e43910059156761c3b63fc2d3c4ac31

		{
			"ip":"134.201.250.155",
			"type":"ipv4",
			"continent_code":"NA",
			"continent_name":"North America",
			"country_code":"US",
			"country_name":"United States",
			"region_code":"CA",
			"region_name":"California",
			"city":"Los Angeles",
			"zip":"90012",
			"latitude":34.0655517578125,
			"longitude":-118.24053955078125,
			"location":
			{
				"geoname_id":5368361,
				"capital":"Washington D.C.",
				"languages":[{"code":"en","name":"English","native":"English"}],
				"country_flag":"http:\/\/assets.ipstack.com\/flags\/us.svg",
				"country_flag_emoji":"\ud83c\uddfa\ud83c\uddf8",
				"country_flag_emoji_unicode":"U+1F1FA U+1F1F8",
				"calling_code":"1","is_eu":false
			}
		}





			В случае ошибки:

		https://api.ipstack.com/134.201.250.155?access_key=7e43910059156761c3b63fc2d3c4ac31

		{
			"success":false,
			"error":
			{
				"code":105,
				"type":"https_access_restricted",
				"info":"Access Restricted - Your current Subscription Plan does not support HTTPS Encryption."
			}
		}






		{
			"success":false,
			"error":
			{
				"code":104,
				"type":"usage_limit_reached",
				"info":"Your monthly usage limit has been reached. Please upgrade your Subscription Plan."
			}
		}





		* Класс, соотвецтвующий этому JSON ответу - для автоматического парсинга
		* 
		*/
		private class APIResponse
		{
			public bool? success { get; set; }

			public class error_
			{
				public int code { get; set; }
				public string type { get; set; }
				public string info { get; set; }
			}

			public error_ error { get; set; }

			/* Ответ без ошибки */

			public string ip { get; set; }
			public string type { get; set; }
			public string continent_code { get; set; }
			public string continent_name { get; set; }
			public string country_code { get; set; }
			public string country_name { get; set; }
			public string region_code { get; set; }
			public string region_name { get; set; }
			public string city { get; set; }
			public string zip { get; set; }
			public double? latitude { get; set; }
			public double? longitude { get; set; }


			/* location не интересна */
		}

		private static async Task ParseSingle(ApplicationDbContext dbContext, IPStackAPIResponse IPStackAPIResponse)
		{
			APIResponse Result = JsonConvert.DeserializeObject<APIResponse>(IPStackAPIResponse.Response);

			if (Result.success != null)
			{
				if (Result.success == false)
				{
					/* Если это исчерпание лимита или ошибка HTTPS завершаем работу цикла
					*/
					if (Result.error != null)
					{
						if (Result.error.code == 104)
						{
							Message.Write("IPStackAPICycle.ParseSingle", $"usage_limit_reached - EXIT");
							Exit = true;
							return;
						}
						else if (Result.error.code == 105)
						{
							Message.Write("IPStackAPICycle.ParseSingle", $"https_access_restricted - EXIT");
							Exit = true;
							return;
						}
					}

					Message.Write("IPStackAPICycle.ParseSingle", $"Result.success == false. IPStackAPIResponse.Address = {IPv4.Address.ToString(IPStackAPIResponse.Address)}. IPStackAPIResponse.Response = \"{IPStackAPIResponse.Response}\"");

					return;
				}
				else
				{
					Message.Write("IPStackAPICycle.ParseSingle", $"Result.success == true - НЕОБЫЧНО, обычно поле success отсуцтвует. IPStackAPIResponse.Address = {IPv4.Address.ToString(IPStackAPIResponse.Address)}. IPStackAPIResponse.Response = \"{IPStackAPIResponse.Response}\"");
				}
			}

			if (Result.ip != IPv4.Address.ToString(IPStackAPIResponse.Address))
			{
				Message.Write("IPStackAPICycle.ParseSingle", $"Result.ip != IPv4.Address.ToString(IPStackAPIResponse.Address) IPStackAPIResponse.Address = {IPv4.Address.ToString(IPStackAPIResponse.Address)}. IPStackAPIResponse.Response = \"{IPStackAPIResponse.Response}\"");
				return;
			}

			if (Result.type != "ipv4")
			{
				Message.Write("IPStackAPICycle.ParseSingle", $"Result.type != \"ipv4\" IPStackAPIResponse.Address = {IPv4.Address.ToString(IPStackAPIResponse.Address)}. IPStackAPIResponse.Response = \"{IPStackAPIResponse.Response}\"");
				return;
			}

			var IPv4Information = await
				(from ipv4information in dbContext.IPv4Informations
				 where ipv4information.Address == IPStackAPIResponse.Address &&
					   ipv4information.Source == Source.IPStack
				 select ipv4information)
				.FirstOrDefaultAsync();

			if (IPv4Information == null)
			{
				IPv4Information = new Information();
				IPv4Information.Address = IPStackAPIResponse.Address;
				IPv4Information.Source = Source.IPStack;
				dbContext.Entry(IPv4Information).State = EntityState.Added;
			}

			await IPv4Information.SetContinentCodeAsync(dbContext, Result.continent_code);
			await IPv4Information.SetContinentNameAsync(dbContext, Result.continent_name);
			await IPv4Information.SetCountryCodeAsync(dbContext, Result.country_code);
			await IPv4Information.SetCountryNameAsync(dbContext, Result.country_name);
			await IPv4Information.SetRegionCodeAsync(dbContext, Result.region_code);
			await IPv4Information.SetRegionNameAsync(dbContext, Result.region_name);
			await IPv4Information.SetCityAsync(dbContext, Result.city);
			await IPv4Information.SetPostalCodeAsync(dbContext, Result.zip);

			IPv4Information.Latitude = (float?)Result.latitude;
			IPv4Information.Longitude = (float?)Result.longitude;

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
					Message.WriteDbUpdateException("IPStackAPICycle.ParseSingle", DbUpdateException);
					Message.WriteException("IPStackAPICycle.ParseSingle", DbUpdateException);
					throw new Exception("DbUpdateException in IPStackAPICycle.ParseSingle", DbUpdateException);
				}
			}

			IPv4Information.Detach(dbContext);
		}
	}
}
