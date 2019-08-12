using System;
using System.Linq;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoIP.Controllers
{
	public class MapController : BaseController
	{
		public class IPv4InformationViewModel
		{
			public Models.IPv4.Information IPv4Information { get; set; }
		}

		public async Task<IActionResult> IPv4Information(Int64 Id)
		{
			var IPv4InformationViewModel = new IPv4InformationViewModel();

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				IPv4InformationViewModel.IPv4Information = await
					(from ipv4information in dbContext.IPv4Informations
													  .Include(p => p.ContinentCode)
													  .Include(p => p.ContinentName)
													  .Include(p => p.CountryCode)
													  .Include(p => p.CountryName)
													  .Include(p => p.RegionCode)
													  .Include(p => p.RegionName)
													  .Include(p => p.City)
													  .Include(p => p.PostalCode)
					 where ipv4information.Id == Id
					 select ipv4information)
					.FirstOrDefaultAsync();
			}

			if (IPv4InformationViewModel.IPv4Information == null)
			{
				return Error($"Нет IPv4Information с Id {Id}");
			}

			if (IPv4InformationViewModel.IPv4Information.Latitude == null || IPv4InformationViewModel.IPv4Information.Longitude == null)
			{
				return Error("Latitude == null OR Longitude == null");
			}

			if (IPv4InformationViewModel.IPv4Information.Latitude < -90 || IPv4InformationViewModel.IPv4Information.Latitude > 90)
			{
				return Error("Latitude < -90 OR Latitude > 90");
			}

			if (IPv4InformationViewModel.IPv4Information.Longitude < -180 || IPv4InformationViewModel.IPv4Information.Longitude > 180)
			{
				return Error("Longitude < -180 || Longitude > 180");
			}

			return View(IPv4InformationViewModel);
		}

		public class CoordinatesViewModel
		{
			public float Latitude { get; set; }
			public float Longitude { get; set; }
		}

		public IActionResult Coordinates(float Latitude, float Longitude)
		{
			var CoordinatesViewModel = new CoordinatesViewModel();

			if (Latitude < -90 || Latitude > 90)
			{
				return Error("Latitude < -90 || Latitude > 90");
			}

			if (Longitude < -180 || Longitude > 180)
			{
				return Error("Longitude < -180 || Longitude > 180");
			}

			CoordinatesViewModel.Latitude = Latitude;
			CoordinatesViewModel.Longitude = Longitude;

			return View(CoordinatesViewModel);
		}
	}
}
