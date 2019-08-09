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
			/* Запросы бывают очень долгими
			 * Таблица AddressIPv4, к примеру, очень большая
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
			optionsBuilder.UseSqlServer(ConnectionString);
		}






		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
