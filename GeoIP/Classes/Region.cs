using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace GeoIP.Classes
{
	public static class Region
	{
		/* Стандарт ISO 3166-2
		 * 
		 * Например, UA-30 - Это город Киев
		 * 
		 * Параметр RegionCode - в таком формате: код страны дефис номер региона
		*/
		public static string Name(string RegionCode)
		{
			/* "Украина" */
			if (RegionCode == "UA-05")
			{
				return "Винницкая область";
			}
			else if (RegionCode == "UA-07")
			{
				return "Волынская область";
			}
			else if (RegionCode == "UA-09")
			{
				return "Луганская область";
			}
			else if (RegionCode == "UA-12")
			{
				return "Днепропетровская область";
			}
			else if (RegionCode == "UA-14")
			{
				return "Донецкая область";
			}
			else if (RegionCode == "UA-18")
			{
				return "Житомирская область";
			}
			else if (RegionCode == "UA-56")
			{
				return "Ровненская область";
			}
			else if (RegionCode == "UA-21")
			{
				return "Закарпатская область";
			}
			else if (RegionCode == "UA-23")
			{
				return "Запорожская область";
			}
			else if (RegionCode == "UA-26")
			{
				return "Ивано-Франковская область";
			}
			else if (RegionCode == "UA-30")
			{
				return "Город Киев";
			}
			else if (RegionCode == "UA-32")
			{
				return "Киевская область";
			}
			else if (RegionCode == "UA-35")
			{
				return "Кировоградская область";
			}
			else if (RegionCode == "UA-40")
			{
				return "Город Севастополь";
			}
			else if (RegionCode == "UA-43")
			{
				return "Автономная Республика Крым";
			}
			else if (RegionCode == "UA-46")
			{
				return "Львовская область";
			}
			else if (RegionCode == "UA-48")
			{
				return "Николаевская область";
			}
			else if (RegionCode == "UA-51")
			{
				return "Одесская область";
			}
			else if (RegionCode == "UA-53")
			{
				return "Полтавская область";
			}
			else if (RegionCode == "UA-59")
			{
				return "Сумская область";
			}
			else if (RegionCode == "UA-61")
			{
				return "Тернопольская область";
			}
			else if (RegionCode == "UA-63")
			{
				return "Харьковская область";
			}
			else if (RegionCode == "UA-65")
			{
				return "Херсонская область";
			}
			else if (RegionCode == "UA-68")
			{
				return "Хмельницкая область";
			}
			else if (RegionCode == "UA-71")
			{
				return "Черкасская область";
			}
			else if (RegionCode == "UA-74")
			{
				return "Черниговская область";
			}
			else if (RegionCode == "UA-77")
			{
				return "Черновицкая область";
			}

			return null;
		}
	}
}
