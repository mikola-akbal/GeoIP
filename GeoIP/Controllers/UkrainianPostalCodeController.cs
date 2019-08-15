using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GeoIP.Classes;
using GeoIP.Models;
using GeoIP.Models.UkrainianPost;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoIP.Controllers
{
	public class UkrainianPostalCodeController : BaseController
	{
		[HttpGet]
		public IActionResult ImportAddressPhone()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> ImportAddressPhone(IFormFile File)
		{
			if (File == null)
			{
				return LocalRedirect("/PostalCode/ImportAddressPhone");
			}

			using (Stream Stream = File.OpenReadStream())
			{
				using (StreamReader StreamReader = new StreamReader(Stream))
				{
					while (true)
					{
						string Line = StreamReader.ReadLine();

						// Конец файла
						if (Line == null)
						{
							break;
						}

						if (Line.Length < 10)
						{
							continue;
						}

						string[] Elements = Line.Split(';');
						if (Elements == null)
						{
							return Error($"Elements == null. Line = {Line}");
						}

						if (Elements.Length != 6)
						{
							return Error($"Elements.Length != 6. Line = {Line}");
						}

						string Code = Elements[0];
						if (Code.Length != 5)
						{
							return Error($"Code.Length != 5. Line = {Line}");
						}

						string Region = Elements[1];
						if (Region.Length == 0)
						{
							Region = null;
						}

						string District = Elements[2];
						if (District.Length == 0)
						{
							District = null;
						}

						string City = Elements[3];
						if (City.Length == 0)
						{
							City = null;
						}

						string Address = Elements[4];
						if (Address.Length == 0)
						{
							Address = null;
						}

						string Phone = Elements[5];
						if (Phone.Length == 0)
						{
							Phone = null;
						}

						using (ApplicationDbContext dbContext = new ApplicationDbContext())
						{
							UkrainianPostalCode UkrainianPostalCode = await
								(from ukrainianpostalcode in dbContext.UkrainianPostalCodes
								 where ukrainianpostalcode.Code == Code
								 select ukrainianpostalcode)
								.FirstOrDefaultAsync();

							if (UkrainianPostalCode == null)
							{
								UkrainianPostalCode = new UkrainianPostalCode();
								UkrainianPostalCode.Code = Code;
								UkrainianPostalCode.Region = Region;
								UkrainianPostalCode.District = District;
								UkrainianPostalCode.City = City;

								dbContext.Entry(UkrainianPostalCode).State = EntityState.Added;
							}

							UkrainianPostalCode.Address = Address;
							UkrainianPostalCode.Phone = Phone;

							await dbContext.SaveChangesAsync();
						}
					}
				}
			}

			return Notification("Done");
		}
	}
}
