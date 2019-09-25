USE GeoIP
GO

SELECT TOP(200) * FROM IPv4NetBlocks
WHERE Completed = 1

SELECT COUNT(*) FROM IPv4NetBlocks
WHERE Completed = 1

SELECT COUNT(*) FROM IPv4NetBlocks
WHERE Completed = 0

SELECT * FROM IPv4NetBlocks
WHERE Completed = 0
ORDER BY Mask DESC

SELECT DmDbPartitionStats.row_count AS Count
FROM sys.dm_db_partition_stats AS DmDbPartitionStats
INNER JOIN sys.objects AS Objects ON DmDbPartitionStats.object_id = Objects.object_id
WHERE DmDbPartitionStats.index_id = 1 AND Objects.type = 'U' AND Objects.name = 'IPv4Informations'

SELECT COUNT(*) FROM IPv4Informations
WHERE RetrieveTime >= '2019.09.26'

