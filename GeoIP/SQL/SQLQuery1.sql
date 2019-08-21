SELECT TOP(200) * FROM IPv4NetBlocks
WHERE Completed = 1

SELECT COUNT(*) FROM IPv4NetBlocks
WHERE Completed = 1

SELECT DmDbPartitionStats.row_count AS Count
FROM sys.dm_db_partition_stats AS DmDbPartitionStats
INNER JOIN sys.objects AS Objects ON DmDbPartitionStats.object_id = Objects.object_id
WHERE DmDbPartitionStats.index_id = 1 AND Objects.type = 'U' AND Objects.name = 'IPv4Informations'

SELECT * FROM IPv4NetBlocks
WHERE Completed = 0
ORDER BY Mask DESC

SELECT COUNT(*) FROM IPv4IPInfoWebResponses
--43048

SELECT COUNT(*) FROM IPv4KeyCDNWebResponses
--10333

SELECT COUNT(*) FROM IPv4KeyCDNAPIResponses
--4359
