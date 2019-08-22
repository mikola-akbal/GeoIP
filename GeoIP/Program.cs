using System;
using GeoIP.Classes;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;

namespace GeoIP
{
	public class Program
	{
		public static void Main(string[] args)
		{
			try
			{
				CreateWebHostBuilder(args).Build().Run();
			}
			catch (Exception Exception)
			{
				Message.Write("Main", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("Main", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
		}

		public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
			WebHost.CreateDefaultBuilder(args)
				.UseStartup<Startup>();
	}
}
