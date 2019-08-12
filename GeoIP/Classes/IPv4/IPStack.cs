using GeoIP.Models;
using GeoIP.Models.IPv4;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using HtmlAgilityPack;
using System.Globalization;

namespace GeoIP.Classes.IPv4
{
	public static class IPStack
	{
		/* HTML код, получаемый со страницы https://ipstack.com/
		 * (с помощью инжектируемого в неё JavaScript скрипта)

		<div class="rows">
			<div class="row string" data-object="ip">
				<i></i>ip: <span>"91.237.250.165"</span>
			</div>

			<div class="row string" data-object="type">
				<i></i>type: <span>"ipv4"</span>
			</div>

			<div class="row string" data-object="continent_code">
				<i></i>continent_code: <span>"EU"</span>
			</div>

			<div class="row string" data-object="continent_name">
				<i></i>continent_name: <span>"Europe"</span>
			</div>

			<div class="row null" data-object="country_code">
				<i></i>country_code: <span>null</span>
			</div>

			<div class="row null" data-object="country_name">
				<i></i>country_name: <span>null</span>
			</div>

			<div class="row string" data-object="region_code">
				<i></i>region_code: <span>null</span>
			</div>

			<div class="row null" data-object="region_name">
				<i></i>region_name: <span>null</span>
			</div>

			<div class="row null" data-object="city">
				<i></i>city: <span>null</span>
			</div>

			<div class="row null" data-object="zip">
				<i></i>zip: <span>null</span>
			</div>

			<div class="row number" data-object="latitude">
				<i></i>latitude: <span>47</span>
			</div>

			<div class="row number" data-object="longitude">
				<i></i>longitude: <span>8</span>
			</div>

			<div class="row array" data-object="location">
				<i></i>location: <span>Object {}</span>

				<div class="subrows">
					<div class="row null" data-object="geoname_id">
							<i></i>geoname_id: <span>null</span>
					</div>

					<div class="row null" data-object="capital">
							<i></i>capital: <span>null</span>
					</div>

					<div class="row array" data-object="languages">
						<i></i>languages: <span>Object {}</span>
					</div>
								
					<div class="row null" data-object="country_flag">
						<i></i>country_flag: <span>null</span>
					</div>
								
					<div class="row null data-object=" country_flag_emoji"="">
						<i></i>country_flag_emoji: <span>null</span>
					</div>

					<div class="row null" data-object="country_flag_emoji_unicode">
						<i></i>country_flag_emoji_unicode: <span>null</span>
					</div>
								
					<div class="row null" data-object="calling_code">
						<i></i>calling_code: <span>null</span>
					</div>

					<div class="row null" data-object="is_eu">
						<i></i>is_eu: <span>null</span>
					</div>
				</div>
			</div>

			<div class="row array open" data-object="time_zone">
				<i></i>time_zone: <span>Object{}</span>
					
				<div class="subrows">
					<div class="row string" data-object="id">
						<i></i>id: <span>"Europe/Kiev"</span>
					</div>
						
					<div class="row string" data-object="current_time">
						<i></i>current_time: <span>"2019-08-03T05:43:33+03:00"</span>
					</div>

					<div class="row number" data-object="gmt_offset">
						<i></i>gmt_offset: <span>10800</span>
					</div>

					<div class="row string" data-object="code">
						<i></i>code: <span>"EEST"</span>
					</div>

					<div class="row boolean" data-object="is_daylight_saving">
						<i></i>is_daylight_saving: <span>true</span>
					</div>
				</div>
			</div>

			<div class="row array" data-object="currency">
				<i></i>currency: <span>Object{}</span>
					
				<div class="subrows">
					<div class="row null" data-object="code">
						<i></i>code: <span>null</span>
					</div>

					<div class="row null" data-object="name">
						<i></i>name: <span>null</span>
					</div>

					<div class="row null" data-object="plural">
						<i></i>plural: <span>null</span>
					</div>

					<div class="row null" data-object="symbol">
						<i></i>symbol: <span>null</span>
					</div>

					<div class="row null" data-object="symbol_native">
						<i></i>symbol_native: <span>null</span>
					</div>
				</div>
			</div>

			<div class="row array" data-object="connection">
				<i></i>connection: <span>Object{}</span>

				<div class="subrows">
					<div class="row number" data-object="asn">
						<i></i>asn: <span>30860</span>
					</div>

					<div class="row string" data-object="isp">
						<i></i>isp: <span>"Virtual Systems LLC"</span>
					</div>
				</div>
			</div>

			<div class="row array" data-object="security">
				<i></i>security: <span>Object{}</span>

				<div class="subrows">
					<div class="row boolean" data-object="is_proxy">
						<i></i>is_proxy: <span>false</span>
					</div>

					<div class="row null" data-object="proxy_type">
						<i></i>proxy_type: <span>null</span>
					</div>

					<div class="row boolean" data-object="is_crawler">
						<i></i>is_crawler: <span>false</span>
					</div>

					<div class="row null" data-object="crawler_name">
						<i></i>crawler_name: <span>null</span>
					</div>

					<div class="row null" data-object="crawler_type">
						<i></i>crawler_type: <span>null</span>
					</div>

					<div class="row boolean" data-object="is_tor">
						<i></i>is_tor: <span>false</span>
					</div>

					<div class="row string" data-object="threat_level">
						<i></i>threat_level: <span>"low"</span>
					</div>

					<div class="row null" data-object="threat_types">
						<i></i>threat_types: <span>null</span>
					</div>
				</div>
			</div>
		</div>

		*/





		/* Тут Trim включает двойные кавычки
		 * Поэтому нужно вызывать
		 * Функции IPv4.Information.SetXXXXXAsync кавычки не тримят
		*/
		private static readonly char[] TrimCharacters = new char[] { ' ', '\t', '\v', '\r', '\n', '\"' };





		public static async Task WebData(string Data)
		{
			HtmlDocument HtmlDocument = new HtmlDocument();
			HtmlDocument.LoadHtml(Data);

			/************************ IP *************************/

			HtmlNode DivIP = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='ip']");
			if (DivIP == null)
			{
				await Message.WriteAsync("IPStack.WebData", "В данных нет div ip");
				return;
			}

			HtmlNode SpanIP = DivIP.SelectSingleNode("./span");
			if (SpanIP == null)
			{
				await Message.WriteAsync("IPStack.WebData", "В div ip нет span");
				return;
			}

			string SpanIPText = SpanIP.InnerText;
			SpanIPText = SpanIPText.Trim(TrimCharacters);
			SpanIPText = HttpUtility.HtmlDecode(SpanIPText);

			UInt32 Address;
			try
			{
				Address = IPv4.Address.ToUInt32(SpanIPText);
			}
			catch (FormatException exception)
			{
				await Message.WriteAsync("IPStack.WebData", $"Ошибка формата IPv4. SpanIPText = {SpanIPText}. exception.Message = {exception.Message}");
				return;
			}

			/************************ Type *************************/

			HtmlNode DivType = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='type']");
			if (DivType == null)
			{
				await Message.WriteAsync("IPStack.WebData", "В данных нет div type");
				return;
			}

			HtmlNode SpanType = DivType.SelectSingleNode("./span");
			if (SpanType == null)
			{
				await Message.WriteAsync("IPStack.WebData", "В div type нет span");
				return;
			}

			string SpanTypeText = SpanType.InnerText;
			SpanTypeText = SpanTypeText.Trim(TrimCharacters);
			SpanTypeText = HttpUtility.HtmlDecode(SpanTypeText);

			if (SpanTypeText != "ipv4")
			{
				await Message.WriteAsync("IPStack.WebData", $"Это не IPv4. SpanTypeText = {SpanTypeText}");
				return;
			}

			/************************ ContinentCode *************************/

			string ContinentCode = null;

			HtmlNode DivContinentCode = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='continent_code']");
			if (DivContinentCode != null)
			{
				HtmlNode SpanContinentCode = DivContinentCode.SelectSingleNode("./span");
				if (SpanContinentCode != null)
				{
					string SpanContinentCodeText = SpanContinentCode.InnerText;
					if (SpanContinentCodeText != null)
					{
						if (SpanContinentCodeText != "null")
						{
							ContinentCode = SpanContinentCodeText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ ContinentName *************************/

			string ContinentName = null;

			HtmlNode DivContinentName = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='continent_name']");
			if (DivContinentName != null)
			{
				HtmlNode SpanContinentName = DivContinentName.SelectSingleNode("./span");
				if (SpanContinentName != null)
				{
					string SpanContinentNameText = SpanContinentName.InnerText;
					if (SpanContinentNameText != null)
					{
						if (SpanContinentNameText != "null")
						{
							ContinentName = SpanContinentNameText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ CountryCode *************************/

			string CountryCode = null;

			HtmlNode DivCountryCode = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='country_code']");
			if (DivCountryCode != null)
			{
				HtmlNode SpanCountryCode = DivCountryCode.SelectSingleNode("./span");
				if (SpanCountryCode != null)
				{
					string SpanCountryCodeText = SpanCountryCode.InnerText;
					if (SpanCountryCodeText != null)
					{
						if (SpanCountryCodeText != "null")
						{
							CountryCode = SpanCountryCodeText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ CountryName *************************/

			string CountryName = null;

			HtmlNode DivCountryName = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='country_name']");
			if (DivCountryName != null)
			{
				HtmlNode SpanCountryName = DivCountryName.SelectSingleNode("./span");
				if (SpanCountryName != null)
				{
					string SpanCountryNameText = SpanCountryName.InnerText;
					if (SpanCountryNameText != null)
					{
						if (SpanCountryNameText != "null")
						{
							CountryName = SpanCountryNameText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ RegionCode *************************/

			string RegionCode = null;

			HtmlNode DivRegionCode = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='region_code']");
			if (DivRegionCode != null)
			{
				HtmlNode SpanRegionCode = DivRegionCode.SelectSingleNode("./span");
				if (SpanRegionCode != null)
				{
					string SpanRegionCodeText = SpanRegionCode.InnerText;
					if (SpanRegionCodeText != null)
					{
						if (SpanRegionCodeText != "null")
						{
							RegionCode = SpanRegionCodeText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ RegionName *************************/

			string RegionName = null;

			HtmlNode DivRegionName = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='region_name']");
			if (DivRegionName != null)
			{
				HtmlNode SpanRegionName = DivRegionName.SelectSingleNode("./span");
				if (SpanRegionName != null)
				{
					string SpanRegionNameText = SpanRegionName.InnerText;
					if (SpanRegionNameText != null)
					{
						if (SpanRegionNameText != "null")
						{
							RegionName = SpanRegionNameText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ City *************************/

			string City = null;

			HtmlNode DivCity = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='city']");
			if (DivCity != null)
			{
				HtmlNode SpanCity = DivCity.SelectSingleNode("./span");
				if (SpanCity != null)
				{
					string SpanCityText = SpanCity.InnerText;
					if (SpanCityText != null)
					{
						if (SpanCityText != "null")
						{
							City = SpanCityText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ PostalCode *************************/

			string PostalCode = null;

			HtmlNode DivPostalCode = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='zip']");
			if (DivPostalCode != null)
			{
				HtmlNode SpanPostalCode = DivPostalCode.SelectSingleNode("./span");
				if (SpanPostalCode != null)
				{
					string SpanPostalCodeText = SpanPostalCode.InnerText;
					if (SpanPostalCodeText != null)
					{
						if (SpanPostalCodeText != "null")
						{
							PostalCode = SpanPostalCodeText.Trim(TrimCharacters);
						}
					}
				}
			}

			/************************ Latitude *************************/

			float? Latitude = null;

			HtmlNode DivLatitude = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='latitude']");
			if (DivLatitude != null)
			{
				HtmlNode SpanLatitude = DivLatitude.SelectSingleNode("./span");
				if (SpanLatitude != null)
				{
					string SpanLatitudeText = SpanLatitude.InnerText;
					if (SpanLatitudeText != null)
					{
						SpanLatitudeText = SpanLatitudeText.Trim(TrimCharacters);
						SpanLatitudeText = HttpUtility.HtmlDecode(SpanLatitudeText);

						if (SpanLatitudeText != "null")
						{
							try
							{
								Latitude = float.Parse(SpanLatitudeText, CultureInfo.InvariantCulture);
							}
							catch (FormatException)
							{
								await Message.WriteAsync("IPStack.WebData", $"Ошибка формата в Latitude. SpanLatitudeText = \"{SpanLatitudeText}\"");
							}
						}
					}
				}
			}

			/************************ Longitude *************************/

			float? Longitude = null;

			HtmlNode DivLongitude = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='longitude']");
			if (DivLongitude != null)
			{
				HtmlNode SpanLongitude = DivLongitude.SelectSingleNode("./span");
				if (SpanLongitude != null)
				{
					string SpanLongitudeText = SpanLongitude.InnerText;
					if (SpanLongitudeText != null)
					{
						SpanLongitudeText = SpanLongitudeText.Trim(TrimCharacters);
						SpanLongitudeText = HttpUtility.HtmlDecode(SpanLongitudeText);

						if (SpanLongitudeText != "null")
						{
							try
							{
								Longitude = float.Parse(SpanLongitudeText, CultureInfo.InvariantCulture);
							}
							catch (FormatException)
							{
								await Message.WriteAsync("IPStack.WebData", $"Ошибка формата в Longitude. SpanLongitudeText = \"{SpanLongitudeText}\"");
							}
						}
					}
				}
			}

			/************************ TimeZone *************************/

			string TimeZone = null;

			HtmlNode DivTimeZone = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='time_zone']");
			if (DivTimeZone != null)
			{
				HtmlNode DivId = DivTimeZone.SelectSingleNode("./div/div[@data-object='id']");
				if (DivId != null)
				{
					HtmlNode SpanId = DivId.SelectSingleNode("./span");
					if (SpanId != null)
					{
						string SpanIdText = SpanId.InnerText;
						if (SpanIdText != null)
						{
							if (SpanIdText != "null")
							{
								TimeZone = SpanIdText.Trim(TrimCharacters);
							}
						}
					}
				}
			}

			/************************ ASN *************************/

			UInt32? ASN = null;

			HtmlNode DivASN = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='asn']");
			if (DivASN != null)
			{
				HtmlNode SpanASN = DivASN.SelectSingleNode("./span");
				if (SpanASN != null)
				{
					string SpanASNText = SpanASN.InnerText;
					if (SpanASNText != null)
					{
						SpanASNText = SpanASNText.Trim(TrimCharacters);
						SpanASNText = HttpUtility.HtmlDecode(SpanASNText);

						if (SpanASNText != "null")
						{
							if (SpanASNText.Length > 0)
							{
								UInt32 PreparedASN = 0;
								bool formatException = false;
								try
								{
									PreparedASN = UInt32.Parse(SpanASNText);
								}
								catch (FormatException)
								{
									formatException = true;
									await Message.WriteAsync("IPStack.WebData", $"Ошибка формата в ASN. SpanASNText = \"{SpanASNText}\"");
								}

								if (!formatException)
								{
									ASN = PreparedASN;
								}
							}
						}
					}
				}
			}

			/************************ ISP *************************/

			string ISP = null;

			HtmlNode DivISP = HtmlDocument.DocumentNode.SelectSingleNode("//div[@data-object='isp']");
			if (DivISP != null)
			{
				HtmlNode SpanISP = DivISP.SelectSingleNode("./span");
				if (SpanISP != null)
				{
					string SpanISPText = SpanISP.InnerText;
					if (SpanISPText != null)
					{
						if (SpanISPText != "null")
						{
							ISP = SpanISPText.Trim(TrimCharacters);
						}
					}
				}
			}

			/*****************************************************/

			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				var IPv4Information = await
					(from ipv4information in dbContext.IPv4Informations
					 where ipv4information.Address == Address &&
						   ipv4information.Source == Source.IPStack
					 select ipv4information)
					.FirstOrDefaultAsync();

				if (IPv4Information == null)
				{
					IPv4Information = new Information();
					IPv4Information.Address = Address;
					IPv4Information.Source = Source.IPStack;
					dbContext.Entry(IPv4Information).State = EntityState.Added;
				}

				IPv4Information.ASN = ASN;
				await IPv4Information.SetISPAsync(dbContext, ISP);
				await IPv4Information.SetContinentCodeAsync(dbContext, ContinentCode);
				await IPv4Information.SetContinentNameAsync(dbContext, ContinentName);
				await IPv4Information.SetCountryCodeAsync(dbContext, CountryCode);
				await IPv4Information.SetCountryNameAsync(dbContext, CountryName);
				await IPv4Information.SetRegionCodeAsync(dbContext, RegionCode);
				await IPv4Information.SetRegionNameAsync(dbContext, RegionName);
				await IPv4Information.SetCityAsync(dbContext, City);
				IPv4Information.Latitude = Latitude;
				IPv4Information.Longitude = Longitude;
				await IPv4Information.SetPostalCodeAsync(dbContext, PostalCode);
				await IPv4Information.SetTimeZoneAsync(dbContext, TimeZone);

				IPv4Information.RetrieveTime = DateTime.UtcNow.ToLocalTime();

				await dbContext.SaveChangesAsync();
			}
		}
	}
}
