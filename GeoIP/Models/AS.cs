using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using GeoIP.Models.Query;
using System.Threading.Tasks;

namespace GeoIP.Models
{
	/* Модель - Autonomous Systems
	 * 
	 * На данный ммоент взяты только относящиеся к UA,
	 * возможно, добавяцца другие
	*/
	public class AS
	{
		public Int64 Id { get; set; }

		/* AS Number - это 32-битное число, идентификатор автономной системы,
		 * такой как интернет-провайдер
		*/
		public UInt32 Number { get; set; }

		/* Номинальная земля, которой принадлежит AS
		 * Двухбуквенный код ISO 3166-1
		 * 
		 * Информация с ipinfo.io, фактическая земля может отличацца
		*/
		public string NominalCountryCode { get; set; }

		/* AS Name:
		 * 
		 * 	PJSC "Ukrtelecom", Kyivski Telekomunikatsiyni Merezhi LLC etc
		*/
		public string Name { get; set; }

		// Кол-во IP
		public UInt64 IPCount { get; set; }

		// Время получения основных сведений - со странички https://ipinfo.io/countries/CC
		public DateTime RetrieveTime { get; set; }

		/* Дополнительное со странички https://ipinfo.io/ASXXXXX
		 * 
		*/
		public string Domain { get; set; }
		public string Registry { get; set; }
		public string Type { get; set; }
		public DateTime? Allocated { get; set; }










		// Общее количество записей в таблице
		public static async Task<UInt64> GetRecordsCountAsync()
		{
			/* Transact-SQL, Querying Dynamic Management Views
			 * 
			 * Indexes.index_id = 1    -   Clustered index
			 * Objects.is_ms_shipped = 0    -    Object is NOT created by an internal SQL Server component
			*/
			string Query =
@"
SELECT PartitionStats.row_count AS Count
FROM sys.indexes AS Indexes
INNER JOIN sys.objects AS Objects ON Indexes.object_id = Objects.object_id
INNER JOIN sys.dm_db_partition_stats AS PartitionStats ON Indexes.object_id = PartitionStats.object_id AND Indexes.index_id = PartitionStats.index_id
WHERE Indexes.index_id = 1 AND Objects.is_ms_shipped = 0 AND Objects.name = 'ASs'
";

			CountBig CountBig;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
				CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
			}

			return (UInt64)CountBig.Count;
		}
	}

	public class ASConfiguration : IEntityTypeConfiguration<AS>
	{
		public void Configure(EntityTypeBuilder<AS> builder)
		{
			builder.Property(p => p.Number).HasColumnType("INT");

			builder.Property(p => p.NominalCountryCode).IsRequired();
			builder.Property(p => p.NominalCountryCode).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.Name).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.IPCount).HasColumnType("BIGINT");

			builder.Property(p => p.Domain).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Registry).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Type).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.RetrieveTime).HasColumnType("DATETIME2(2)");
			builder.Property(p => p.Allocated).HasColumnType("DATETIME2(2)");
		}
	}
}
