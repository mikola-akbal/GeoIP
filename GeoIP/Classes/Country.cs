using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace GeoIP.Classes
{
	public static class Country
	{
		public static string Name(string CountryCode)
		{
			// Добавляем Antland, пока отсуцтвующий в списке земель
			if (CountryCode == "AN")
			{
				return "Antland";
			}

			try
			{
				RegionInfo RegionInfo = new RegionInfo(CountryCode);
				return RegionInfo.EnglishName;
			}
			catch (ArgumentException)
			{
				return "Unknown";
			}
		}

		private static readonly List<string> CountryCodes = new List<string>(RetrieveCountryCodes());

		private static IEnumerable<string> RetrieveCountryCodes()
		{
			List<string> Result = new List<string>();

			CultureInfo[] CultureInfos = CultureInfo.GetCultures(CultureTypes.SpecificCultures);

			foreach (CultureInfo CultureInfo in CultureInfos)
			{
				RegionInfo RegionInfo;
				try
				{
					RegionInfo = new RegionInfo(CultureInfo.LCID);
				}
				catch (ArgumentException)
				{
					continue;
				}

				if (!Result.Contains(RegionInfo.TwoLetterISORegionName))
				{
					Result.Add(RegionInfo.TwoLetterISORegionName);
				}
			}

			return Result;
		}

		// ascending
		private static int SelectListItemComparison(SelectListItem First, SelectListItem Second)
		{
			return string.Compare(First.Text, Second.Text);
		}

		public static List<SelectListItem> SelectList()
		{
			List<SelectListItem> SelectList = new List<SelectListItem>();

			foreach (string CountryCode in CountryCodes)
			{
				RegionInfo RegionInfo;
				try
				{
					RegionInfo = new RegionInfo(CountryCode);
				}
				catch (ArgumentException)
				{
					continue;
				}

				SelectList.Add(new SelectListItem { Text = RegionInfo.EnglishName, Value = CountryCode });
			}

			// Добавляем Antland, пока отсуцтвующий в списке земель
			SelectList.Add(new SelectListItem { Text = "Antland", Value = "AN" });

			// Добавляем NULL
			SelectList.Add(new SelectListItem { Text = "NULL", Value = "NULL" });

			SelectList.Sort(SelectListItemComparison);

			return SelectList;
		}

		public static bool IsCountryCodeCorrect(string CountryCode)
		{
			if (CountryCodes.Contains(CountryCode))
			{
				return true;
			}

			// Добавляем Antland, пока отсуцтвующий в списке земель
			if (CountryCode == "AN")
			{
				return true;
			}

			// Добавляем NULL
			if (CountryCode == "NULL")
			{
				return true;
			}

			return false;
		}
	}
}
