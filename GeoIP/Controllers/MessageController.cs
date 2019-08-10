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
	public class MessageController : BaseController
	{
		public class ListPortionViewModel : PortionViewModel
		{
			public IEnumerable<Message> Messages { get; set; }
		}

		[NonAction]
		private async Task<ListPortionViewModel> ListPortionModel(UInt32 Skip = 0)
		{
			ListPortionViewModel ListPortion = new ListPortionViewModel();

			ListPortion.Skip = Skip;

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				ListPortion.RecordsCount = (UInt32)await
					(from message in dbContext.Messages
					 select message)
					.CountAsync();

				ListPortion.NormalizeSkip();

				ListPortion.Messages = await
					(from message in dbContext.Messages
					 orderby message.Time descending
					 select message)
					.Skip((int)ListPortion.Skip)
					.Take((int)ListPortion.RecordsPerPortion)
					.ToListAsync();

				ListPortion.Messages = ListPortion.Messages.Reverse();
			}

			return ListPortion;
		}

		[HttpGet]
		public async Task<PartialViewResult> ListPortion(UInt32 Skip = 0)
		{
			ListPortionViewModel ListPortion = await ListPortionModel(Skip);

			return PartialView(ListPortion);
		}

		public class ListViewModel
		{
			public ListPortionViewModel ListPortion { get; set; }
		}

		[HttpGet]
		public async Task<IActionResult> List()
		{
			ListViewModel List = new ListViewModel();
			List.ListPortion = await ListPortionModel();

			return View(List);
		}

		[HttpGet]
		public async Task<IActionResult> Clear()
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var Messages = await
					(from message in dbContext.Messages
					 select message)
					.ToListAsync();

				dbContext.Messages.RemoveRange(Messages);
				await dbContext.SaveChangesAsync();
			}

			return LocalRedirect("/Message/List");
		}
	}
}
