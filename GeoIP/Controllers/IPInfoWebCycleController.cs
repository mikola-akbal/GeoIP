using GeoIP.Classes;
using Microsoft.AspNetCore.Mvc;
using GeoIP.Classes.IPv4;

namespace GeoIP.Controllers
{
	public class IPInfoWebCycleController : BaseController
	{
		[HttpGet]
		public string Run()
		{
			IPInfoWebCycle.Run();
			return "Run - Done";
		}

		[HttpGet]
		public string Stop()
		{
			IPInfoWebCycle.Stop();
			return "Stop - Done";
		}

		[HttpGet]
		public string ResponseCount()
		{
			return IPInfoWebResponse.Count().ToString();
		}
	}
}
