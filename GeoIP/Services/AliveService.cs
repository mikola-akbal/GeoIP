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
		private Timer _timer;

		public Task StartAsync(CancellationToken cancellationToken)
		{
			//Message.Write("TimedHostedService.StartAsync", "Timed Background Service is starting.");

			_timer = new Timer(DoWork, null, TimeSpan.Zero,
				TimeSpan.FromSeconds(5));

			return Task.CompletedTask;
		}

		private void DoWork(object state)
		{
			//Message.Write("TimedHostedService.DoWork", "Timed Background Service is working.");
		}

		public Task StopAsync(CancellationToken cancellationToken)
		{
			//Message.Write("TimedHostedService.StopAsync", "Timed Background Service is stopping.");

			_timer?.Change(Timeout.Infinite, 0);

			return Task.CompletedTask;
		}

		public void Dispose()
		{
			_timer?.Dispose();
		}
	}
}
