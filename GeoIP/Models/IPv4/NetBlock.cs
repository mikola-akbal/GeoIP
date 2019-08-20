using GeoIP.Classes;
using GeoIP.Models.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;

namespace GeoIP.Models.IPv4
{
	public class NetBlock
	{
		public Int64 Id { get; set; }

		/* ASN - Autonomous System Number
		 * 32-битное число, идентификатор автономной системы
		*/
		public UInt32 ASN { get; set; }

		/* Адрес блока - маска ниже
		 * Intel Byte Order
		*/
		public UInt32 Address { get; set; }

		// Маска - число значащих битов в адресе блока - 0...32
		public Byte Mask { get; set; }

		/* Номинальная земля, которой принадлежит нетблок
		 * Двухбуквенный код ISO 3166-1
		 * Сведения из IPInfo, фактическая земля может отличацца
		*/
		public string NominalCountryCode { get; set; }

		// Описание
		public string Description { get; set; }

		public DateTime RetrieveTime { get; set; }
















		// 212.69.15.0/24
		public string Representation()
		{
			return Classes.IPv4.Address.ToString(Address) + "/" + Mask;
		}

		/* Младший адрес в нетблоке
		 * Intel Byte Order
		*/
		public UInt32 LessAddress()
		{
			if (Mask > 32)
			{
				throw new ArgumentOutOfRangeException("Mask", "AddressIPv4 Mask > 32");
			}

			UInt32 LessAddressMask;
			if (Mask == 0)
			{
				LessAddressMask = 0x00000000;
			}
			else
			{
				LessAddressMask = (UInt32)0xFFFFFFFF << (32 - Mask);
			}

			return (Address & LessAddressMask);
		}

		/* Старший адрес в нетблоке
		 * Intel Byte Order
		*/
		public UInt32 GreaterAddress()
		{
			if (Mask > 32)
			{
				throw new ArgumentOutOfRangeException("Mask", "AddressIPv4 Mask > 32");
			}

			UInt32 GreaterAddressMask;
			if (Mask == 32)
			{
				GreaterAddressMask = 0x00000000;
			}
			else
			{
				GreaterAddressMask = (UInt32)0xFFFFFFFF >> Mask;
			}

			return (Address | GreaterAddressMask);
		}

		/* Ёмкость нетблока
		 * Количество адресов в нетблоке
		*/
		public UInt64 Capacity()
		{
			return (UInt64)0x0000000000000001 << (32 - Mask);
		}

		/* Если Source указан, возвращает количество адресов, для которых получены сведения из указанного источника
		 * 
		 * Если Source НЕ указан, возвращает количество адресов, для которых получены сведения из любого источника
		 * Если по одному адресу несколько строк из разных источников - то это один адрес
		*/
		public async Task<UInt64> RetrievedCountAsync(Source? Source = null)
		{
			// Transact-SQL
			string Query;
			if (Source != null)
			{
				Query = $"SELECT COUNT_BIG(*) AS Count FROM IPv4Informations WHERE Address >= {(Int32)LessAddress()} AND Address <= {(Int32)GreaterAddress()} AND Source = {(Byte)Source}";
			}
			else
			{
				Query = $"SELECT COUNT_BIG(*) AS Count FROM (SELECT Address FROM IPv4Informations WHERE Address >= {(Int32)LessAddress()} AND Address <= {(Int32)GreaterAddress()} GROUP BY Address) AS TempTable";
			}

			CountBig CountBig;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
				CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
			}

			return (UInt64)CountBig.Count;
		}

		/* Если Source указан, возвращает количество адресов, для которых ещё НЕ получены сведения из указанного источника
		 * Если Source НЕ указан, возвращает количество адресов, для которых ещё НЕ получены сведения из любого источника
		*/
		public async Task<UInt64> NotRetrievedCountAsync(Source? Source = null)
		{
			UInt64 RetrievedCount = await RetrievedCountAsync(Source);

			return (Capacity() - RetrievedCount);
		}

		/* Потоко-статический член нужно оставлять неинициализированным
		 * Иначе какие-то баги
		*/
		[NotMapped]
		[ThreadStatic]
		private static Random Random;

		/* Если Source указан, возвращает случайный адрес, для которого ещё не получены сведения из указанного источника
		 * Если Source НЕ указан, возвращает случайный адрес, для которого ещё не получены сведения из любого источника
		 * Возвращает null, если таковых нет, т.е. сведения по всем адресам этого нетблока уже получены
		 * Intel Byte Order
		*/
		public async Task<UInt32?> GetRandomNotRetrievedAsync(ApplicationDbContext dbContext, Source? Source = null)
		{
			UInt32 LessAddress_ = LessAddress();
			UInt32 GreaterAddress_ = GreaterAddress();

			// Transact-SQL
			string Query = $"SELECT Address AS Value FROM IPv4Informations WHERE Address >= {(Int32)LessAddress_} AND Address <= {(Int32)GreaterAddress_}";

			if (Source != null)
			{
				Query += $" AND Source = {(Byte)Source}";
			}
			else
			{
				Query += $" GROUP BY Address";
			}

#pragma warning disable EF1000 // Possible SQL injection vulnerability.
			List<Int32Value> Int32Values = await dbContext.Int32Value.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.

			int Capacity_ = (int)Capacity();

			if (Int32Values.Count >= Capacity_)
			{
				return null;
			}

			if (Random == null)
			{
				Random = new Random((int)DateTime.UtcNow.Ticks);
			}

			int RandomOffset = (int)(Capacity_ * Random.NextDouble());
			if (RandomOffset == Capacity_)
			{
				RandomOffset = Capacity_ - 1;
			}

			UInt32 Address = LessAddress_ + (UInt32)RandomOffset;

			/* В таблице требование уникальности пары {Address, Source}
			 * и мы либо выбираем адреса с одинаковым Source в заданном дипазоне,
			 * либо группируем их по адресу, т.е. адреса в этом списке уникальны.
			 * Случай полного покрытия пространства адресов в этом нетблоке
			 * отсеиваецца выше условием: if (Int32Values.Count >= capacity)
			 * Т.е. этот цикл однозначно найдёт в этом списке отсуцтвующий адрес,
			 * сделав не больше одного круга.
			*/
			while (true)
			{
				bool Contains = false;
				foreach (Int32Value Int32Value in Int32Values)
				{
					if (Int32Value.Value == (Int32)Address)
					{
						Contains = true;
						break;
					}
				}

				if (!Contains)
				{
					return Address;
				}

				Address++;

				if (Address > GreaterAddress_)
				{
					Address = LessAddress_;
				}
			}
		}

		/* "Лёгкий" вариант функции GetRandomNotRetrieveAsync()
		 * Вместо "тяжёлой" выборки всех уже полученных адресов,
		 * делает "лёгкое" угадывание - выбирает несколько случайных адресов
		 * и смотрит получены ли они. Если найден неполученный - возвращает этот адрес.
		 * Если угадать не удалось, возвращает null.
		*/
		public async Task<UInt32?> GetRandomNotRetrievedLightAsync(ApplicationDbContext dbContext, Source? Source = null)
		{
			UInt32 LessAddress_ = LessAddress();
			UInt32 Capacity_ = (UInt32)Capacity();

			if (Random == null)
			{
				Random = new Random((int)DateTime.UtcNow.Ticks);
			}

			const UInt32 RandomAddressesNominalCount = 5;
			List<UInt32> RandomAddresses = new List<UInt32>();

			for (UInt32 Index = 0; Index < RandomAddressesNominalCount; Index++)
			{
				UInt32 RandomOffset = (UInt32)(Capacity_ * Random.NextDouble());
				if (RandomOffset == Capacity_)
				{
					RandomOffset = Capacity_ - 1;
				}

				UInt32 RandomAddress = LessAddress_ + RandomOffset;
				// Только уникальные
				if (!RandomAddresses.Contains(RandomAddress))
				{
					RandomAddresses.Add(RandomAddress);
				}
			}

			if (RandomAddresses.Count == 0)
			{
				await Message.WriteAsync("IPv4.NetBlock.GetRandomNotRetrievedLightAsync()", $"RandomAddresses.Count == 0. (!) Фигня какая-то, нет адресов, которые нужно смотреть.");
				return null;
			}

			// Transact-SQL
			string Query = "SELECT Address AS Value FROM IPv4Informations WHERE ((1 = 0)";

			foreach (UInt32 RandomAddress in RandomAddresses)
			{
				Query += $" OR Address = {(Int32)RandomAddress}";
			}

			Query += ")";

			if (Source != null)
			{
				Query += $" AND Source = {(Byte)Source}";
			}
			else
			{
				Query += $" GROUP BY Address";
			}

#pragma warning disable EF1000 // Possible SQL injection vulnerability.
			List<Int32Value> Int32Values = await dbContext.Int32Value.FromSql(Query).ToListAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.

			// Все есть
			if (Int32Values.Count >= RandomAddresses.Count)
			{
				return null;
			}

			foreach (UInt32 RandomAddress in RandomAddresses)
			{
				bool Contains = false;
				foreach (Int32Value Int32Value in Int32Values)
				{
					if ((UInt32)Int32Value.Value == RandomAddress)
					{
						Contains = true;
						break;
					}
				}

				if (!Contains)
				{
					return RandomAddress;
				}
			}

			// Сюда, по идее, управление не доходит
			return null;
		}

		/* Если ASN указан, возвращает количество нетблоков, принадлежащих этому ASN
		 * Если ASN НЕ указан, возвращает общее количество нетблоков в таблице
		*/
		public static async Task<UInt64> GetCountAsync(UInt32? ASN = null)
		{
			// Transact-SQL
			string Query;

			if (ASN != null)
			{
				Query = $"SELECT COUNT_BIG(*) AS Count FROM IPv4NetBlocks WHERE ASN = {(UInt32)ASN}";
			}
			else
			{
				/* Transact-SQL, Querying Dynamic Management Views
				 * 
				 * Indexes.index_id = 1    -   Clustered index
				 * Objects.is_ms_shipped = 0    -    Object is NOT created by an internal SQL Server component
				*/
				Query =
@"
SELECT DmDbPartitionStats.row_count AS Count
FROM sys.dm_db_partition_stats AS DmDbPartitionStats
INNER JOIN sys.objects AS Objects ON DmDbPartitionStats.object_id = Objects.object_id
WHERE DmDbPartitionStats.index_id = 1 AND Objects.type = 'U' AND Objects.name = 'IPv4NetBlocks'
";
			}

			CountBig CountBig;
			using (ApplicationDbContext dbContext = new ApplicationDbContext())
			{
#pragma warning disable EF1000 // Possible SQL injection vulnerability.
				CountBig = await dbContext.CountBig.FromSql(Query).FirstOrDefaultAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.
			}

			return (UInt64)CountBig.Count;
		}

		/* Возвращает случайный NetBlock
		*/
		public static async Task<NetBlock> GetRandomAsync(ApplicationDbContext dbContext, bool Detach = true)
		{
			int Count = (int)await GetCountAsync();
			if (Count < 1)
			{
				await Message.WriteAsync("IPv4.NetBlock.GetRandomAsync", "NetBlock Count < 1");
				return null;
			}

			if (Random == null)
			{
				Random = new Random((int)DateTime.UtcNow.Ticks);
			}

			int RandomSkip = (int)(Count * Random.NextDouble());
			if (RandomSkip == Count)
			{
				RandomSkip = Count - 1;
			}

			// Transact-SQL
			string Query = $"SELECT * FROM IPv4NetBlocks ORDER BY Id OFFSET {RandomSkip} ROWS FETCH NEXT 1 ROWS ONLY";

#pragma warning disable EF1000 // Possible SQL injection vulnerability.
			NetBlock NetBlock = await dbContext.IPv4NetBlocks.FromSql(Query).FirstOrDefaultAsync();
#pragma warning restore EF1000 // Possible SQL injection vulnerability.

			if (NetBlock != null)
			{
				if (Detach)
				{
					dbContext.Entry(NetBlock).State = EntityState.Detached;
				}
			}

			return NetBlock;
		}
	}

	public class NetBlockConfiguration : IEntityTypeConfiguration<NetBlock>
	{
		public void Configure(EntityTypeBuilder<NetBlock> builder)
		{
			builder.Property(p => p.ASN).HasColumnType("INT");
			builder.Property(p => p.Address).HasColumnType("INT");

			builder.Property(p => p.NominalCountryCode).HasColumnType("NVARCHAR(MAX)");
			builder.Property(p => p.Description).HasColumnType("NVARCHAR(MAX)");

			builder.Property(p => p.RetrieveTime).HasColumnType("DATETIME2(2)");
		}
	}
}
