using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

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

		public class IPv4ASViewModel
		{
			public UInt32 ASN { get; set; }
			public UInt64 NetBlockCount { get; set; }
			public Classes.IPv4.Statistics.GrouppingModel Groupping { get; set; }
		}

		[HttpGet]
		public async Task<IActionResult> IPv4AS(UInt32 ASN)
		{
			IPv4ASViewModel IPv4ASViewModel = new IPv4ASViewModel();
			IPv4ASViewModel.ASN = ASN;

			// Transact-SQL
			string Query = $"SELECT * FROM IPv4NetBlocks WHERE ASN = {(Int32)ASN}";

			IEnumerable<Models.IPv4.NetBlock> NetBlocks;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
				NetBlocks = await dbContext.IPv4NetBlocks.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
			}

			IPv4ASViewModel.NetBlockCount = (UInt64)NetBlocks.Count();

			if (IPv4ASViewModel.NetBlockCount == 0)
			{
				return Error($"Нет нетблоков с ASN {ASN}");
			}

			IPv4ASViewModel.Groupping = await Classes.IPv4.Statistics.Groupping(NetBlocks);

			return View(IPv4ASViewModel);
		}
	}
}
