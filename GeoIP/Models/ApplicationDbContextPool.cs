using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models
{
	public static class ApplicationDbContextPool
	{
		private static DbContextPool<ApplicationDbContext> Pool = CreatePool();

		private static DbContextPool<ApplicationDbContext> CreatePool()
		{
			return new DbContextPool<ApplicationDbContext>(new DbContextOptions());

			return new DbContextPool<ApplicationDbContext>(new DbContextOptions(
				options => options.UseSqlServer(
					Configuration.GetConnectionString("DefaultConnection"),
					SQLOptions =>
					{
						SQLOptions.EnableRetryOnFailure();
						SQLOptions.CommandTimeout(60); // seconds
					}
				)));
		}

		public static ApplicationDbContext Get()
		{
			return null;
		}

		public static void Free(ApplicationDbContext dbContext)
		{

		}
	}
}
