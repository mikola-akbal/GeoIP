SELECT CountryCode, COUNT(*) FROM AddressIPv4
GROUP BY CountryCode
--71

SELECT CountryName, COUNT(*) FROM AddressIPv4
GROUP BY CountryName
--73

SELECT RegionCode, COUNT(*) FROM AddressIPv4
GROUP BY RegionCode
--118

SELECT RegionName, COUNT(*) FROM AddressIPv4
GROUP BY RegionName
--253

SELECT City, COUNT(*) FROM AddressIPv4
GROUP BY City
--1363

SELECT PostalCode, COUNT(*) FROM AddressIPv4
GROUP BY PostalCode
--1758

-- удалить, наверна. указываецца очень редко
-- и что означает вообще непонятно
SELECT MetroCode, COUNT(*) FROM AddressIPv4
GROUP BY MetroCode
--19

SELECT TimeZone, COUNT(*) FROM AddressIPv4
GROUP BY TimeZone
--75

-- ни одного повторения - все разные
SELECT Domain, COUNT(*) FROM AddressIPv4
GROUP BY Domain
--11705

-- NULL 2735865
-- 380       39
-- 7          1
-- 1          1
-- наверна не нужен
SELECT PhoneCode, COUNT(*) FROM AddressIPv4
GROUP BY PhoneCode
--4

