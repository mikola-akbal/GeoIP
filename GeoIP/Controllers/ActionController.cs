using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using Microsoft.AspNetCore.Mvc;

namespace GeoIP.Controllers
{
	public class ActionController : BaseController
	{
		public async Task<IActionResult> SplitIPv4NetBlock(Int64 Id)
		{
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var NetBlock = await
					(from ipv4netblock in dbContext.IPv4NetBlocks
					 where ipv4netblock.Id == Id
					 select ipv4netblock)
					.FirstOrDefaultAsync();

				if (NetBlock == null)
				{
					return Error($"IPv4 Нетблока с Id {Id} в базе данных нет");
				}

				if (NetBlock.Mask >= 32)
				{
					return Error($"NetBlock.Mask >= 32");
				}

				var SplitNetBlock0 = new Models.IPv4.NetBlock();

				SplitNetBlock0.ASN = NetBlock.ASN;

				UInt32 Mask = (UInt32)0xFFFFFFFF << (32 - NetBlock.Mask);
				SplitNetBlock0.Address = NetBlock.Address & Mask;

				SplitNetBlock0.Mask = (Byte)(NetBlock.Mask + 1);
				SplitNetBlock0.NominalCountryCode = NetBlock.NominalCountryCode;
				SplitNetBlock0.Description = NetBlock.Description + $" - {Id}.0";
				SplitNetBlock0.RetrieveTime = DateTime.UtcNow.ToLocalTime();
				SplitNetBlock0.Completed = NetBlock.Completed;
				SplitNetBlock0.IPInfoCompleted = NetBlock.IPInfoCompleted;
				SplitNetBlock0.KeyCDNCompleted = NetBlock.KeyCDNCompleted;
				SplitNetBlock0.IPStackCompleted = NetBlock.IPStackCompleted;

				dbContext.Entry(SplitNetBlock0).State = EntityState.Added;

				var SplitNetBlock1 = new Models.IPv4.NetBlock();

				SplitNetBlock1.ASN = NetBlock.ASN;

				UInt32 One = (UInt32)0x00000001 << (32 - NetBlock.Mask - 1);
				SplitNetBlock1.Address = (NetBlock.Address & Mask) | One;

				SplitNetBlock1.Mask = (Byte)(NetBlock.Mask + 1);
				SplitNetBlock1.NominalCountryCode = NetBlock.NominalCountryCode;
				SplitNetBlock1.Description = NetBlock.Description + $" - {Id}.1";
				SplitNetBlock1.RetrieveTime = DateTime.UtcNow.ToLocalTime();
				SplitNetBlock1.Completed = NetBlock.Completed;
				SplitNetBlock1.IPInfoCompleted = NetBlock.IPInfoCompleted;
				SplitNetBlock1.KeyCDNCompleted = NetBlock.KeyCDNCompleted;
				SplitNetBlock1.IPStackCompleted = NetBlock.IPStackCompleted;

				dbContext.Entry(SplitNetBlock1).State = EntityState.Added;

				await dbContext.SaveChangesAsync();

				return Notification("Done");
			}
		}
	}
}
