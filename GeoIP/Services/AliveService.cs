using GeoIP.Models;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GeoIP.Services
{
	internal class AliveService : IHostedService, IDisposable
	{
		private Timer Timer;

		public Task StartAsync(CancellationToken cancellationToken)
		{
			Timer = new Timer(Alive, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
			return Task.CompletedTask;
		}

		private static Mutex IPInfoRetrieveWebCycleMutex = new Mutex();

		private static void IPInfoRetrieveWebCycle()
		{
			if (!IPInfoRetrieveWebCycleMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = Classes.IPv4.IPInfo.RetrieveWebCycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.Write("AliveService.IPInfoRetrieveWebCycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\". InnerExceptionType = {Exception.InnerException?.GetType().Name}. InnerExceptionMessage = \"{Exception.InnerException?.Message}\".");
			}
			finally
			{
				IPInfoRetrieveWebCycleMutex.ReleaseMutex();
			}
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
