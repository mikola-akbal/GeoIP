USE GeoIP
GO

/* Всё российское
*/
SELECT

Inf.Address,
Inf.RetrieveTime,
Inf.ASN,
Isp.Value AS 'ISP',
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude,
TimeZone.Value AS 'TimeZone'

FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.IspId = Isp.Id

LEFT JOIN ContinentCodes AS ContCode
ON Inf.ContinentCodeId = ContCode.Id

LEFT JOIN ContinentNames AS ContName
ON Inf.ContinentNameId = ContName.Id

LEFT JOIN CountryCodes AS CountryCode
ON Inf.CountryCodeId = CountryCode.Id

LEFT JOIN CountryNames AS CountryName
ON Inf.CountryNameId = CountryName.Id

LEFT JOIN RegionCodes AS RegCode
ON Inf.RegionCodeId = RegCode.Id

LEFT JOIN RegionNames AS RegName
ON Inf.RegionNameId = RegName.Id

LEFT JOIN Cities AS City
ON Inf.CityId = City.Id

LEFT JOIN PostalCodes AS PostCode
ON Inf.PostalCodeId = PostCode.Id

LEFT JOIN TimeZones AS TimeZone
ON Inf.TimeZoneId = TimeZone.Id

WHERE CountryCode.Value = 'RU'

/**********************************************************************************************************/

/* Российские регионы
*/
SELECT RegionNameId, COUNT(*) AS 'Count' INTO TempTable32e6587e36f53985c2983a8419 FROM IPv4Informations
WHERE CountryCodeId = 6 /* RU */
GROUP BY RegionNameId;

SELECT RegName.Value AS 'RegionName', Tmp.Count FROM TempTable32e6587e36f53985c2983a8419 AS Tmp

LEFT JOIN RegionNames AS RegName
ON Tmp.RegionNameId = RegName.Id

ORDER BY Tmp.Count DESC;

DROP TABLE TempTable32e6587e36f53985c2983a8419;

/**********************************************************************************************************/

/* Похожее на Крым
*/
SELECT

Inf.Address,
Inf.RetrieveTime,
Inf.ASN,
Isp.Value AS 'ISP',
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude,
TimeZone.Value AS 'TimeZone'

FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.IspId = Isp.Id

LEFT JOIN ContinentCodes AS ContCode
ON Inf.ContinentCodeId = ContCode.Id

LEFT JOIN ContinentNames AS ContName
ON Inf.ContinentNameId = ContName.Id

LEFT JOIN CountryCodes AS CountryCode
ON Inf.CountryCodeId = CountryCode.Id

LEFT JOIN CountryNames AS CountryName
ON Inf.CountryNameId = CountryName.Id

LEFT JOIN RegionCodes AS RegCode
ON Inf.RegionCodeId = RegCode.Id

LEFT JOIN RegionNames AS RegName
ON Inf.RegionNameId = RegName.Id

LEFT JOIN Cities AS City
ON Inf.CityId = City.Id

LEFT JOIN PostalCodes AS PostCode
ON Inf.PostalCodeId = PostCode.Id

LEFT JOIN TimeZones AS TimeZone
ON Inf.TimeZoneId = TimeZone.Id

WHERE RegName.Value LIKE '%Krym%' OR
RegName.Value LIKE '%Crim%'

/**********************************************************************************************************/

/* Похожее на Лугандонию
*/
SELECT

Inf.Address,
Inf.RetrieveTime,
Inf.ASN,
Isp.Value AS 'ISP',
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude,
TimeZone.Value AS 'TimeZone'

FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.IspId = Isp.Id

LEFT JOIN ContinentCodes AS ContCode
ON Inf.ContinentCodeId = ContCode.Id

LEFT JOIN ContinentNames AS ContName
ON Inf.ContinentNameId = ContName.Id

LEFT JOIN CountryCodes AS CountryCode
ON Inf.CountryCodeId = CountryCode.Id

LEFT JOIN CountryNames AS CountryName
ON Inf.CountryNameId = CountryName.Id

LEFT JOIN RegionCodes AS RegCode
ON Inf.RegionCodeId = RegCode.Id

LEFT JOIN RegionNames AS RegName
ON Inf.RegionNameId = RegName.Id

LEFT JOIN Cities AS City
ON Inf.CityId = City.Id

LEFT JOIN PostalCodes AS PostCode
ON Inf.PostalCodeId = PostCode.Id

LEFT JOIN TimeZones AS TimeZone
ON Inf.TimeZoneId = TimeZone.Id

WHERE RegName.Value LIKE '%Donet%' OR
RegName.Value LIKE '%Lugan%'
