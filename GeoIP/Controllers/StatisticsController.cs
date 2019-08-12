using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;

namespace GeoIP.Controllers
{
	public class StatisticsController : BaseController
	{
		public class IPv4NetBlockViewModel
		{
			public Models.IPv4.NetBlock NetBlock { get; set; }
			public Classes.IPv4.Statistics.GrouppingModel Groupping { get; set; }
		}

		[HttpGet]
		public async Task<IActionResult> IPv4NetBlock(Int64 Id)
		{
			IPv4NetBlockViewModel IPv4NetBlockViewModel = new IPv4NetBlockViewModel();

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				IPv4NetBlockViewModel.NetBlock = await
					(from ipv4netblock in dbContext.IPv4NetBlocks
					 where ipv4netblock.Id == Id
					 select ipv4netblock)
					.FirstOrDefaultAsync();
			}

			if (IPv4NetBlockViewModel.NetBlock == null)
			{
				return Error($"Не найден IPv4.NetBlock с Id {Id}");
			}

			IPv4NetBlockViewModel.Groupping = await Classes.IPv4.Statistics.Groupping(IPv4NetBlockViewModel.NetBlock);

			return View(IPv4NetBlockViewModel);
		}
	}
}
