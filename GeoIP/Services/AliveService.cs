using GeoIP.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GeoIP.Services
{
	internal class AliveService : IHostedService, IDisposable
	{
		private Timer Timer;

		public Task StartAsync(CancellationToken cancellationToken)
		{

			Timer = new Timer(Alive, null, TimeSpan.Zero, TimeSpan.FromSeconds(15));
			return Task.CompletedTask;
		}

		private static void IPInfoRetrieveWebCycle()
		{
			Task Task = Classes.IPv4.IPInfo.RetrieveWebCycle();
			Task.Wait();
		}

		private void Alive(object state)
		{
			Thread IPInfoRetrieveWebCycleThread = new Thread(IPInfoRetrieveWebCycle);
			IPInfoRetrieveWebCycleThread.Start();
		}

		public Task StopAsync(CancellationToken cancellationToken)
		{
			Timer?.Change(Timeout.Infinite, 0);
			return Task.CompletedTask;
		}

		public void Dispose()
		{
			Timer?.Dispose();
		}
	}
}
