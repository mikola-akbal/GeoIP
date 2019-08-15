using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models.UkrainianPost
{
	/* Почтовые коды Украины
	*/
	public class UkrainianPostalCode
	{
		public Int64 Id { get; set; }

		/* 5 цифр в виде строки
		*/
		public string Code { get; set; }

		// Область
		public string Region { get; set; }

		// Район
		public string District { get; set; }

		// Населённый пункт
		public string City { get; set; }

		// Адрес почтового отделения
		public string Address { get; set; }

		// Телефон почтового отделения
		public string Phone { get; set; }








		public static async Task<string> GetLocationAsync(string Code)
		{
			if (Code == null)
			{
				return null;
			}

			UkrainianPostalCode UkrainianPostalCode;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				UkrainianPostalCode = await
					(from ukrainianpostalcode in dbContext.UkrainianPostalCodes
					 where ukrainianpostalcode.Code == Code
					 select ukrainianpostalcode)
					.FirstOrDefaultAsync();
			}

			if (UkrainianPostalCode != null)
			{
				string Result = "";
				bool PreviousPresent = false;

				if (UkrainianPostalCode.Region != null)
				{
					Result += UkrainianPostalCode.Region + " область";
					PreviousPresent = true;
				}

				if (UkrainianPostalCode.District != null)
				{
					if (PreviousPresent)
					{
						Result += ", ";
					}

					Result += UkrainianPostalCode.District + " район";
					PreviousPresent = true;
				}

				if (UkrainianPostalCode.City != null)
				{
					if (PreviousPresent)
					{
						Result += ", ";
					}

					Result += UkrainianPostalCode.City;
					PreviousPresent = true;
				}

				if (UkrainianPostalCode.Address != null)
				{
					if (PreviousPresent)
					{
						Result += ", ";
					}

					Result += UkrainianPostalCode.Address;
					PreviousPresent = true;
				}

				if (UkrainianPostalCode.Phone != null)
				{
					if (PreviousPresent)
					{
						Result += ", ";
					}

					Result += UkrainianPostalCode.Phone;
					PreviousPresent = true;
				}

				return Result;
			}

			/* Код не найден, пробуем область и район */

			if (Code.Length != 5)
			{
				return null;
			}

			UInt32 CodeAsNumber;
			try
			{
				CodeAsNumber = UInt32.Parse(Code);
			}
			catch (FormatException)
			{
				return null;
			}

			UInt32 RegionCode = CodeAsNumber / 1000;
			string RegionName = null;

			if (RegionCode >= 1 && RegionCode <= 6)
			{
				RegionName = "Місто Київ";
			}
			else if (RegionCode >= 7 && RegionCode <= 9)
			{
				RegionName = "Київська область";
			}
			else if (RegionCode >= 10 && RegionCode <= 13)
			{
				RegionName = "Житомирська область";
			}
			else if (RegionCode >= 14 && RegionCode <= 17)
			{
				RegionName = "Чернігівська область";
			}
			else if (RegionCode >= 18 && RegionCode <= 20)
			{
				RegionName = "Черкаська область";
			}
			else if (RegionCode >= 21 && RegionCode <= 24)
			{
				RegionName = "Вінницька область";
			}
			else if (RegionCode >= 25 && RegionCode <= 28)
			{
				RegionName = "Кіровоградська область";
			}
			else if (RegionCode >= 29 && RegionCode <= 32)
			{
				RegionName = "Хмельницька область";
			}
			else if (RegionCode >= 33 && RegionCode <= 35)
			{
				RegionName = "Рівненська область";
			}
			else if (RegionCode >= 36 && RegionCode <= 39)
			{
				RegionName = "Полтавська область";
			}
			else if (RegionCode >= 40 && RegionCode <= 42)
			{
				RegionName = "Сумська область";
			}
			else if (RegionCode >= 43 && RegionCode <= 45)
			{
				RegionName = "Волинська область";
			}
			else if (RegionCode >= 46 && RegionCode <= 48)
			{
				RegionName = "Тернопільська область";
			}
			else if (RegionCode >= 49 && RegionCode <= 53)
			{
				RegionName = "Дніпропетровська область";
			}
			else if (RegionCode >= 54 && RegionCode <= 57)
			{
				RegionName = "Миколаївська область";
			}
			else if (RegionCode >= 58 && RegionCode <= 60)
			{
				RegionName = "Чернівецька область";
			}
			else if (RegionCode >= 61 && RegionCode <= 64)
			{
				RegionName = "Харківська область";
			}
			else if (RegionCode >= 65 && RegionCode <= 68)
			{
				RegionName = "Одеська область";
			}
			else if (RegionCode >= 69 && RegionCode <= 72)
			{
				RegionName = "Запорізька область";
			}
			else if (RegionCode >= 73 && RegionCode <= 75)
			{
				RegionName = "Херсонська область";
			}
			else if (RegionCode >= 76 && RegionCode <= 78)
			{
				RegionName = "Івано-Франківська область";
			}
			else if (RegionCode >= 79 && RegionCode <= 82)
			{
				RegionName = "Львівська область";
			}
			else if (RegionCode >= 83 && RegionCode <= 87)
			{
				RegionName = "Донецька область";
			}
			else if (RegionCode >= 88 && RegionCode <= 90)
			{
				RegionName = "Закарпатська область";
			}
			else if (RegionCode >= 91 && RegionCode <= 94)
			{
				RegionName = "Луганська область";
			}
			else if (RegionCode >= 95 && RegionCode <= 98)
			{
				RegionName = "Автономна Республіка Крим";
			}
			else if (RegionCode == 99)
			{
				RegionName = "Місто Севастополь";
			}

			string DistrictName = await UkrainianPostalDistrict.GetNameAsync(CodeAsNumber);

			string Result2 = "";

			if (RegionName != null)
			{
				Result2 += RegionName;
			}

			if (DistrictName != null)
			{
				if (RegionName != null)
				{
					Result2 += ", ";
				}

				Result2 += DistrictName;
			}

			return Result2;
		}
	}

	public class UkrainianPostalCodeConfiguration : IEntityTypeConfiguration<UkrainianPostalCode>
	{
		public void Configure(EntityTypeBuilder<UkrainianPostalCode> builder)
		{
			builder.Property(p => p.Code).IsRequired();
			builder.Property(p => p.Code).HasMaxLength(5);

			builder.Property(p => p.Region).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.District).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.City).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.Address).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Phone).HasColumnType("NVARCHAR(MAX)");
		}
	}
}
