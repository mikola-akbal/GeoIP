USE GeoIP;
GO

SELECT PartitionStats.row_count AS Count
FROM sys.indexes AS Indexes
INNER JOIN sys.objects AS Objects ON Indexes.object_id = Objects.object_id
INNER JOIN sys.dm_db_partition_stats AS PartitionStats ON Indexes.object_id = PartitionStats.object_id AND Indexes.index_id = PartitionStats.index_id
WHERE Indexes.index_id = 1 AND Objects.is_ms_shipped = 0 AND Objects.name = 'IPv4Informations'
