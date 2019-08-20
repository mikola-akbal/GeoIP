using GeoIP.Models.Compression;
using GeoIP.Models.Query;
using GeoIP.Models.UkrainianPost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GeoIP.Models
{
	public class ApplicationDbContext : DbContext
	{
		// Строка подключения, устанавливаемая при запуске из настроек
		private static string ConnectionString { get; set; }

		// Вызываецца из Startup.ConfigureServices()
		public static void Configure(IConfiguration Configuration)
		{
			ConnectionString = Configuration.GetConnectionString("DefaultConnection");
		}

		public ApplicationDbContext()
		{
			/* Запросы бывают долгими
			 * Ноутбук слабый
			 * Увеличим таймаут
			*/
			Database.SetCommandTimeout(5 * 60); // в секундах
		}

		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer(ConnectionString, options => options.EnableRetryOnFailure());
		}





		public DbSet<Message> Messages { get; set; }






		public DbSet<ISP> ISPs { get; set; }
		public DbSet<ContinentCode> ContinentCodes { get; set; }
		public DbSet<ContinentName> ContinentNames { get; set; }
		public DbSet<CountryCode> CountryCodes { get; set; }
		public DbSet<CountryName> CountryNames { get; set; }
		public DbSet<RegionCode> RegionCodes { get; set; }
		public DbSet<RegionName> RegionNames { get; set; }
		public DbSet<City> Cities { get; set; }
		public DbSet<PostalCode> PostalCodes { get; set; }
		public DbSet<TimeZone> TimeZones { get; set; }





		public DbSet<IPv4.Information> IPv4Informations { get; set; }
		public DbSet<IPv4.NetBlock> IPv4NetBlocks { get; set; }
		public DbSet<AS> ASs { get; set; }





		public DbSet<UkrainianPostalCode> UkrainianPostalCodes { get; set; }
		public DbSet<UkrainianPostalDistrict> UkrainianPostalDistricts { get; set; }





		public DbSet<IPv4.Response.IPInfoWebResponse> IPv4IPInfoWebResponses { get; set; }
		public DbSet<IPv4.Response.KeyCDNWebResponse> IPv4KeyCDNWebResponses { get; set; }
		public DbSet<IPv4.Response.KeyCDNAPIResponse> IPv4KeyCDNAPIResponses { get; set; }






		public DbQuery<CountBig> CountBig { get; set; }
		public DbQuery<Int64Value> Int64Value { get; set; }
		public DbQuery<Int32Value> Int32Value { get; set; }





		public DbQuery<Groupping.Source> GrouppingSource { get; set; }
		public DbQuery<Groupping.String> GrouppingString { get; set; }
		public DbQuery<Groupping.Int32> GrouppingInt32 { get; set; }
		public DbQuery<Groupping.Int16> GrouppingInt16 { get; set; }
		public DbQuery<Groupping.LatitudeLongitude> GrouppingLatitudeLongitude { get; set; }





		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.ApplyConfiguration(new MessageConfiguration());

			modelBuilder.ApplyConfiguration(new ISPConfiguration());
			modelBuilder.ApplyConfiguration(new ContinentCodeConfiguration());
			modelBuilder.ApplyConfiguration(new ContinentNameConfiguration());
			modelBuilder.ApplyConfiguration(new CountryCodeConfiguration());
			modelBuilder.ApplyConfiguration(new CountryNameConfiguration());
			modelBuilder.ApplyConfiguration(new RegionCodeConfiguration());
			modelBuilder.ApplyConfiguration(new RegionNameConfiguration());
			modelBuilder.ApplyConfiguration(new CityConfiguration());
			modelBuilder.ApplyConfiguration(new PostalCodeConfiguration());
			modelBuilder.ApplyConfiguration(new TimeZoneConfiguration());

			modelBuilder.ApplyConfiguration(new IPv4.InformationConfiguration());
			modelBuilder.Entity<IPv4.Information>().HasAlternateKey(table => new {
				table.Address,
				table.Source
			});
			modelBuilder.Entity<IPv4.Information>().HasIndex(table => table.Address);
			modelBuilder.Entity<IPv4.Information>().HasIndex(table => table.Source);

			modelBuilder.ApplyConfiguration(new IPv4.NetBlockConfiguration());
			modelBuilder.Entity<IPv4.NetBlock>().HasIndex(table => table.ASN);

			modelBuilder.ApplyConfiguration(new ASConfiguration());
			modelBuilder.Entity<AS>().HasAlternateKey(table => table.Number);

			modelBuilder.ApplyConfiguration(new UkrainianPostalCodeConfiguration());
			modelBuilder.Entity<UkrainianPostalCode>().HasAlternateKey(table => table.Code);
			modelBuilder.Entity<UkrainianPostalCode>().HasIndex(table => table.Code);

			modelBuilder.ApplyConfiguration(new UkrainianPostalDistrictConfiguration());
			modelBuilder.Entity<UkrainianPostalDistrict>().HasAlternateKey(table => table.CodeBegin);
			modelBuilder.Entity<UkrainianPostalDistrict>().HasAlternateKey(table => table.CodeEnd);
			modelBuilder.Entity<UkrainianPostalDistrict>().HasIndex(table => table.CodeBegin);
			modelBuilder.Entity<UkrainianPostalDistrict>().HasIndex(table => table.CodeEnd);

			modelBuilder.ApplyConfiguration(new IPv4.Response.IPInfoWebResponseConfiguration());

			modelBuilder.ApplyConfiguration(new IPv4.Response.KeyCDNWebResponseConfiguration());

			modelBuilder.ApplyConfiguration(new IPv4.Response.KeyCDNAPIResponseConfiguration());
		}
	}
}
