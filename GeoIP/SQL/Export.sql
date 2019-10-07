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
SELECT Isp.Value AS 'ISP', COUNT(Isp.Value) AS 'Count' FROM ISPs AS Isp

LEFT JOIN IPv4Informations AS Inf
ON Isp.Id = Inf.ISPId

GROUP BY Isp.Value
ORDER BY COUNT(Isp.Value) DESC

/***************************************************************************/

/* Вариации ContinentCode */
SELECT ContinentCode.Value AS 'ContinentCode', COUNT(ContinentCode.Value) AS 'Count' FROM ContinentCodes AS ContinentCode

LEFT JOIN IPv4Informations AS Inf
ON ContinentCode.Id = Inf.ContinentCodeId

GROUP BY ContinentCode.Value
ORDER BY COUNT(ContinentCode.Value) DESC

/***************************************************************************/

/* Вариации ContinentName */
SELECT ContinentNames.Value AS 'ContinentName', COUNT(ContinentNames.Value) AS 'Count' FROM ContinentNames

LEFT JOIN IPv4Informations AS Inf
ON ContinentNames.Id = Inf.ContinentNameId

GROUP BY ContinentNames.Value
ORDER BY COUNT(ContinentNames.Value) DESC

/***************************************************************************/

/* Вариации CountryCode */
SELECT CountryCodes.Value AS 'CountryCode', COUNT(CountryCodes.Value) AS 'Count' FROM CountryCodes

LEFT JOIN IPv4Informations AS Inf
ON CountryCodes.Id = Inf.CountryCodeId

GROUP BY CountryCodes.Value
ORDER BY COUNT(CountryCodes.Value) DESC

/***************************************************************************/

/* Вариации CountryName */
SELECT CountryNames.Value AS 'CountryName', COUNT(CountryNames.Value) AS 'Count' FROM CountryNames

LEFT JOIN IPv4Informations AS Inf
ON CountryNames.Id = Inf.CountryNameId

GROUP BY CountryNames.Value
ORDER BY COUNT(CountryNames.Value) DESC

/***************************************************************************/

/* Вариации RegionCode */
SELECT RegionCodes.Value AS 'RegionCode', COUNT(RegionCodes.Value) AS 'Count' FROM RegionCodes

LEFT JOIN IPv4Informations AS Inf
ON RegionCodes.Id = Inf.RegionCodeId

GROUP BY RegionCodes.Value
ORDER BY COUNT(RegionCodes.Value) DESC

/***************************************************************************/

/* Вариации RegionName */
SELECT RegionNames.Value AS 'RegionName', COUNT(RegionNames.Value) AS 'Count' FROM RegionNames

LEFT JOIN IPv4Informations AS Inf
ON RegionNames.Id = Inf.RegionNameId

GROUP BY RegionNames.Value
ORDER BY COUNT(RegionNames.Value) DESC

/***************************************************************************/

/* Вариации City */
SELECT Cities.Value AS 'City', COUNT(Cities.Value) AS 'Count' FROM Cities

LEFT JOIN IPv4Informations AS Inf
ON Cities.Id = Inf.CityId

GROUP BY Cities.Value
ORDER BY COUNT(Cities.Value) DESC

/***************************************************************************/

/* Вариации TimeZone */
SELECT TimeZones.Value AS 'TimeZone', COUNT(TimeZones.Value) AS 'Count' FROM TimeZones

LEFT JOIN IPv4Informations AS Inf
ON TimeZones.Id = Inf.TimeZoneId

GROUP BY TimeZones.Value
ORDER BY COUNT(TimeZones.Value) DESC

/***************************************************************************/

/* Вариации PostalCode */
SELECT PostalCodes.Value AS 'PostalCode', COUNT(PostalCodes.Value) AS 'Count' FROM PostalCodes

LEFT JOIN IPv4Informations AS Inf
ON PostalCodes.Id = Inf.PostalCodeId

GROUP BY PostalCodes.Value
ORDER BY COUNT(PostalCodes.Value) DESC

/***************************************************************************/

/* Вариации Latitude, Longitude */
SELECT Inf.Latitude, Inf.Longitude, COUNT(Inf.Latitude) AS 'Count' FROM IPv4Informations AS Inf

GROUP BY Inf.Latitude, Inf.Longitude
ORDER BY COUNT(Inf.Latitude) DESC

/***************************************************************************/
