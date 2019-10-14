USE GeoIP
GO


/* Вариации ISP */
SELECT Isp.Value AS 'ISP', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN ISPs AS Isp
ON Inf.ISPId = Isp.Id

GROUP BY Isp.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации ContinentCode */
SELECT ContinentCode.Value AS 'ContinentCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN ContinentCodes AS ContinentCode
ON ContinentCode.Id = Inf.ContinentCodeId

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
