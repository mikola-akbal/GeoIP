using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;

namespace GeoIP.Controllers
{
	public class ViewController : BaseController
	{
		/******************* IPv4Information ************************************************************/

		public class IPv4InformationPortionViewModel : PortionViewModel
		{
			public IEnumerable<Models.IPv4.Information> IPv4Informations { get; set; }
		}

		[NonAction]
		private async Task<IPv4InformationPortionViewModel> IPv4InformationPortionModel(UInt32 Skip = 0)
		{
			IPv4InformationPortionViewModel IPv4InformationPortion = new IPv4InformationPortionViewModel();

			IPv4InformationPortion.Skip = Skip;

			IPv4InformationPortion.RecordsCount = (UInt32)await Models.IPv4.Information.GetRecordsCountAsync();

			IPv4InformationPortion.NormalizeSkip();

			// Transact-SQL
			string Query = $"SELECT * FROM IPv4Informations ORDER BY Id DESC OFFSET {IPv4InformationPortion.Skip} ROWS FETCH NEXT {IPv4InformationPortion.RecordsPerPortion} ROWS ONLY";

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
				IPv4InformationPortion.IPv4Informations = await dbContext.IPv4Informations
																.Include(p => p.ISP)
																.Include(p => p.ContinentCode)
																.Include(p => p.ContinentName)
																.Include(p => p.CountryCode)
																.Include(p => p.CountryName)
																.Include(p => p.RegionCode)
																.Include(p => p.RegionName)
																.Include(p => p.City)
																.Include(p => p.PostalCode)
																.Include(p => p.TimeZone)
																.FromSql(Query)
																.ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
			}

			IPv4InformationPortion.IPv4Informations = IPv4InformationPortion.IPv4Informations.Reverse();

			return IPv4InformationPortion;
		}

		[HttpGet]
		public async Task<PartialViewResult> IPv4InformationPortion(UInt32 Skip = 0)
		{
			IPv4InformationPortionViewModel IPv4InformationPortion = await IPv4InformationPortionModel(Skip);

			return PartialView(IPv4InformationPortion);
		}

		public class IPv4InformationViewModel
		{
			public IPv4InformationPortionViewModel IPv4InformationPortion { get; set; }
		}

		[HttpGet]
		public async Task<IActionResult> IPv4Information()
		{
			IPv4InformationViewModel IPv4Information = new IPv4InformationViewModel();
			IPv4Information.IPv4InformationPortion = await IPv4InformationPortionModel();

			return View(IPv4Information);
		}

		/******************* IPv4NetBlock ****************************************************************/

		public class IPv4NetBlockPortionViewModel : PortionViewModel
		{
			/* Если ASN указан, то порция списка нетблоков, принадлежащих этому ASN
			 * Если не указан - то порция полного списка нетблоков
			*/
			public UInt32? ASN { get; set; }
			public IEnumerable<Models.IPv4.NetBlock> NetBlocks { get; set; }
		}

		/* Если ASN указан, то порция списка нетблоков, принадлежащих этому ASN
		 * Если не указан - то порция полного списка нетблоков
		*/
		[NonAction]
		private async Task<IPv4NetBlockPortionViewModel> IPv4NetBlockPortionModel(UInt32? ASN, UInt32 Skip = 0)
		{
			IPv4NetBlockPortionViewModel IPv4NetBlockPortionViewModel = new IPv4NetBlockPortionViewModel();

			IPv4NetBlockPortionViewModel.ASN = ASN;
			IPv4NetBlockPortionViewModel.Skip = Skip;

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				IPv4NetBlockPortionViewModel.RecordsCount = (UInt32)await Models.IPv4.NetBlock.GetCountAsync(ASN);

				IPv4NetBlockPortionViewModel.NormalizeSkip();

				if (ASN != null)
				{
					IPv4NetBlockPortionViewModel.NetBlocks = await
						(from ipv4netblock in dbContext.IPv4NetBlocks
						 where ipv4netblock.ASN == (UInt32)ASN
						 orderby ipv4netblock.Id descending
						 select ipv4netblock)
						.Skip((int)IPv4NetBlockPortionViewModel.Skip)
						.Take((int)IPv4NetBlockPortionViewModel.RecordsPerPortion)
						.ToListAsync();
				}
				else
				{
					IPv4NetBlockPortionViewModel.NetBlocks = await
						(from ipv4netblock in dbContext.IPv4NetBlocks
						 orderby ipv4netblock.Id descending
						 select ipv4netblock)
						.Skip((int)IPv4NetBlockPortionViewModel.Skip)
						.Take((int)IPv4NetBlockPortionViewModel.RecordsPerPortion)
						.ToListAsync();
				}

				IPv4NetBlockPortionViewModel.NetBlocks = IPv4NetBlockPortionViewModel.NetBlocks.Reverse();
			}

			return IPv4NetBlockPortionViewModel;
		}

		/* Если ASN указан, то порция списка нетблоков, принадлежащих этому ASN
		 * Если не указан - то порция полного списка нетблоков
		*/
		[HttpGet]
		public async Task<PartialViewResult> IPv4NetBlockPortion(UInt32? ASN, UInt32 Skip = 0)
		{
			IPv4NetBlockPortionViewModel IPv4NetBlockPortionViewModel = await IPv4NetBlockPortionModel(ASN, Skip);

			return PartialView(IPv4NetBlockPortionViewModel);
		}

		public class IPv4NetBlockViewModel
		{
			public IPv4NetBlockPortionViewModel IPv4NetBlockPortion { get; set; }
		}

		/* Если ASN указан, то список нетблоков, принадлежащих этому ASN
		 * Если не указан - то полный список нетблоков
		*/
		[HttpGet]
		public async Task<IActionResult> IPv4NetBlock(UInt32? ASN)
		{
			IPv4NetBlockViewModel IPv4NetBlockViewModel = new IPv4NetBlockViewModel();
			IPv4NetBlockViewModel.IPv4NetBlockPortion = await IPv4NetBlockPortionModel(ASN);

			return View(IPv4NetBlockViewModel);
		}

		/******************* AS **************************************************************************/

		public class ASPortionViewModel : PortionViewModel
		{
			public IEnumerable<AS> ASs { get; set; }
		}

		[NonAction]
		private async Task<ASPortionViewModel> ASPortionModel(UInt32 Skip = 0)
		{
			ASPortionViewModel ASPortionViewModel = new ASPortionViewModel();

			ASPortionViewModel.Skip = Skip;

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ASPortionViewModel.RecordsCount = (UInt32)await Models.AS.GetRecordsCountAsync();

				ASPortionViewModel.NormalizeSkip();

				ASPortionViewModel.ASs = await
					(from aS in dbContext.ASs
					 orderby aS.Id descending
					 select aS)
					.Skip((int)ASPortionViewModel.Skip)
					.Take((int)ASPortionViewModel.RecordsPerPortion)
					.ToListAsync();

				ASPortionViewModel.ASs = ASPortionViewModel.ASs.Reverse();
			}

			return ASPortionViewModel;
		}

		[HttpGet]
		public async Task<PartialViewResult> ASPortion(UInt32 Skip = 0)
		{
			ASPortionViewModel ASPortionViewModel = await ASPortionModel(Skip);

			return PartialView(ASPortionViewModel);
		}

		public class ASViewModel
		{
			public ASPortionViewModel ASPortion { get; set; }
		}

		[HttpGet]
		public async Task<IActionResult> AS()
		{
			ASViewModel ASViewModel = new ASViewModel();
			ASViewModel.ASPortion = await ASPortionModel();

			return View(ASViewModel);
		}
	}
}
