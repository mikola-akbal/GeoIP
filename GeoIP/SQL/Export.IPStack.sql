USE GeoIP
GO

/* Всё от IPStack
 * Исключаем ASN, ISP, TimeZone, Domain - во FREE PLAN ipstack.com эти ведения отсуцтвуют
*/
SELECT
Inf.Address, Inf.RetrieveTime,
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude
FROM IPv4Informations AS Inf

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

WHERE Inf.Source = 7 /* Источник - IPStack */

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

/* IPStack = 7 */
WHERE Source = 7

GROUP BY ContinentNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации CountryCode */
SELECT CountryCodes.Value AS 'CountryCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN CountryCodes
ON CountryCodes.Id = Inf.CountryCodeId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY CountryCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации CountryName */
SELECT CountryNames.Value AS 'CountryName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN CountryNames
ON CountryNames.Id = Inf.CountryNameId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY CountryNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации RegionCode */
SELECT RegionCodes.Value AS 'RegionCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN RegionCodes
ON Inf.RegionCodeId = RegionCodes.Id

/* IPStack = 7 */
WHERE Source = 7

GROUP BY RegionCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации RegionName */
SELECT RegionNames.Value AS 'RegionName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN RegionNames
ON RegionNames.Id = Inf.RegionNameId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY RegionNames.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации City */
SELECT Cities.Value AS 'City', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN Cities
ON Cities.Id = Inf.CityId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY Cities.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации PostalCode */
SELECT PostalCodes.Value AS 'PostalCode', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN PostalCodes
ON PostalCodes.Id = Inf.PostalCodeId

/* IPStack = 7 */
WHERE Source = 7

GROUP BY PostalCodes.Value
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Вариации Latitude, Longitude */
SELECT Inf.Latitude, Inf.Longitude, COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

/* IPStack = 7 */
WHERE Source = 7

GROUP BY Inf.Latitude, Inf.Longitude
ORDER BY COUNT(*) DESC

/***************************************************************************/

/* Общее количество от IPStack */
SELECT COUNT(*) FROM IPv4Informations

/* IPStack = 7 */
WHERE Source = 7

/* 120969 */

/***************************************************************************/

/* Последние загруженные */
SELECT TOP(10) * FROM IPv4Informations
ORDER BY RetrieveTime DESC

/***************************************************************************/

/* Поля, в которых есть RegionCode, но нет RegionName */
SELECT
Inf.Address, Inf.RetrieveTime,
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude
FROM IPv4Informations AS Inf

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

WHERE Inf.Source = 7 /* Источник - IPStack */
AND Inf.RegionCodeId IS NOT NULL
AND Inf.RegionNameId IS NULL
/* По Украине таких нет. Есть 29 записей с таким условием, но принадлежат они Сингапуру и Израилю
*/

/***************************************************************************/

/* Вариации RegionName по Украине */
SELECT RegionNames.Value AS 'RegionName', COUNT(*) AS 'Count' FROM IPv4Informations AS Inf

LEFT JOIN RegionNames
ON RegionNames.Id = Inf.RegionNameId

LEFT JOIN CountryCodes AS CountryCode
ON Inf.CountryCodeId = CountryCode.Id

/* IPStack = 7 */
WHERE /*Source = 7
AND */ CountryCode.Value = 'UA'

GROUP BY RegionNames.Value
ORDER BY RegionNames.Value ASC

/***************************************************************************/

/* Поля, в которых RegionName = UKRAINE */
SELECT
Inf.Source,
Inf.Address, Inf.RetrieveTime,
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude
FROM IPv4Informations AS Inf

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

WHERE RegName.Value = 'UKRAINE'

/***************************************************************************/

/* Поля, в которых нет RegionName, но есть City */
SELECT
Inf.Source,
Inf.Address, Inf.RetrieveTime,
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude
FROM IPv4Informations AS Inf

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

WHERE Inf.Source = 7 /* Источник - IPStack */
AND Inf.RegionNameId IS NOT NULL
AND Inf.CityId IS NULL
/* Значит по ipstack-у для Украины такого нет, чтобы НЕ БЫЛО имени региона, но было имя города
	Наоборот бывает, но мало. 4 варианта RegionName = Kyiv, City = NULL
*/

/***************************************************************************/

/* Поля региона Киев */
SELECT
Inf.Source,
Inf.Address, Inf.RetrieveTime,
ContCode.Value AS 'ContinentCode',
ContName.Value AS 'ContinentName',
CountryCode.Value AS 'CountryCode',
CountryName.Value AS 'CountryName',
RegCode.Value AS 'RegionCode',
RegName.Value AS 'RegionName',
City.Value AS 'City',
PostCode.Value AS 'PostalCode',
Inf.Latitude,
Inf.Longitude
FROM IPv4Informations AS Inf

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

WHERE 1 = 1

/* Источник - IPStack */


AND Inf.Source = 7



AND RegName.Value = 'Kyiv City'


/*
AND (
RegName.Value = 'Kyyiv'
OR RegName.Value = 'Kyyivs''ka Oblast'''
)
*/

/*
AND (
RegName.Value = 'Kyiv'
OR RegName.Value = 'Kyivs''ka Oblast'''
OR RegName.Value = 'Kyyiv'
OR RegName.Value = 'Kyyivs''ka Oblast'''
)
*/

/*
AND (
RegName.Value = 'Kyiv'
OR RegName.Value = 'Kyiv City'
OR RegName.Value = 'Kyivs''ka Oblast'''
OR RegName.Value = 'Kyyiv'
OR RegName.Value = 'Kyyivs''ka Oblast'''
)
*/

/*
AND Inf.Longitude >= 30.58
*/

/* 
*/

/***************************************************************************/


/* Группировка по именам городов для региона Киевской области */
SELECT
City.Value,
COUNT(*)
FROM IPv4Informations AS Inf

LEFT JOIN RegionNames AS RegName
ON Inf.RegionNameId = RegName.Id

LEFT JOIN Cities AS City
ON Inf.CityId = City.Id

WHERE 1 = 1


AND (
RegName.Value = 'Kyiv'
OR RegName.Value = 'Kyiv City'
OR RegName.Value = 'Kyivs''ka Oblast'''
OR RegName.Value = 'Kyyiv'
OR RegName.Value = 'Kyyivs''ka Oblast'''
)

GROUP BY City.Value
ORDER BY City.Value

/* 
*/

/***************************************************************************/


/* Группировка по координатам, принадлежащим Kyiv City */
SELECT
Inf.Latitude,
Inf.Longitude,
COUNT(*)
FROM IPv4Informations AS Inf

LEFT JOIN RegionNames AS RegName
ON Inf.RegionNameId = RegName.Id

WHERE 1 = 1

/* Источник - IPStack */
AND Inf.Source = 7
AND RegName.Value = 'Kyiv City'

GROUP BY Inf.Latitude, Inf.Longitude
ORDER BY COUNT(*) DESC

/***************************************************************************/

