using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GeoIP.Models
{
	public class PooledApplicationDbContext : IDisposable
	{
		public ApplicationDbContext dbContext;

		public PooledApplicationDbContext()
		{
			dbContext = ApplicationDbContextPool.Get();
		}

		public void Dispose()
		{
			if (dbContext != null)
			{
				ApplicationDbContextPool.Free(dbContext);
				dbContext = null;
			}
		}
	}
}
