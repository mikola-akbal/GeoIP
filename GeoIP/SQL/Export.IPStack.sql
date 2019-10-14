USE GeoIP
GO

/* Всё от IPStack */
SELECT
Inf.Address, Inf.RetrieveTime, Inf.ASN,
Isp.Value AS 'ISP',
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
TimeZone.Value AS 'TimeZone',
Inf.Latitude,
Inf.Longitude,
Inf.Domain
FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.ISPId = Isp.Id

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

WHERE Inf.Source = 7 /* Источник - IPStack */

/***************************************************************************/

/* Вариации ISP */
SELECT Isp.Value AS 'ISP', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.ISPId = Isp.Id

/* IPStack = 7 */
WHERE Source = 7

GROUP BY Isp.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации ContinentCode */
SELECT ContinentCode.Value AS 'ContinentCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN ContinentCodes AS ContinentCode
ON ContinentCode.Id = Inf.ContinentCodeId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY ContinentCode.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации ContinentName */
SELECT ContinentNames.Value AS 'ContinentName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN ContinentNames
ON ContinentNames.Id = Inf.ContinentNameId

GROUP BY ContinentNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации CountryCode */
SELECT CountryCodes.Value AS 'CountryCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN CountryCodes
ON CountryCodes.Id = Inf.CountryCodeId

GROUP BY CountryCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации CountryName */
SELECT CountryNames.Value AS 'CountryName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN CountryNames
ON CountryNames.Id = Inf.CountryNameId

GROUP BY CountryNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации RegionCode */
SELECT RegionCodes.Value AS 'RegionCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN RegionCodes
ON Inf.RegionCodeId = RegionCodes.Id

GROUP BY RegionCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации RegionName */
SELECT RegionNames.Value AS 'RegionName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN RegionNames
ON RegionNames.Id = Inf.RegionNameId

GROUP BY RegionNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации City */
SELECT Cities.Value AS 'City', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN Cities
ON Cities.Id = Inf.CityId

GROUP BY Cities.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации TimeZone */
SELECT TimeZones.Value AS 'TimeZone', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN TimeZones
ON TimeZones.Id = Inf.TimeZoneId

GROUP BY TimeZones.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации PostalCode */
SELECT PostalCodes.Value AS 'PostalCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN PostalCodes
ON PostalCodes.Id = Inf.PostalCodeId

GROUP BY PostalCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации Latitude, Longitude */
SELECT Inf.Latitude, Inf.Longitude, COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

GROUP BY Inf.Latitude, Inf.Longitude
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Всего записей в таблице */
SELECT COUNT(*) FROM IPv4Informations
/* 5671745 */

/* KeyCDN = 2 */
SELECT COUNT(*) FROM IPv4Informations
WHERE Source = 2
/* 1589550 */

/* IPInfo = 4 */
SELECT COUNT(*) FROM IPv4Informations
WHERE Source = 4
/* 4081388 */

/* IPStack = 7 */
SELECT COUNT(*) FROM IPv4Informations
WHERE Source = 7
/* 807 */

/***************************************************************************/

SELECT TOP(100) * FROM IPv4Informations
WHERE CityId IS NULL OR RegionNameId IS NULL
