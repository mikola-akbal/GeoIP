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
			Timer = new Timer(Alive, null, TimeSpan.Zero, TimeSpan.FromSeconds(15));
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
				Message.Write("AliveService.IPInfoRetrieveWebCycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("AliveService.IPInfoRetrieveWebCycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				IPInfoRetrieveWebCycleMutex.ReleaseMutex();
			}
		}

		private static Mutex KeyCDNRetrieveAPICycleMutex = new Mutex();

		private static void KeyCDNRetrieveAPICycle()
		{
			if (!KeyCDNRetrieveAPICycleMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = Classes.IPv4.KeyCDN.RetrieveAPICycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.Write("AliveService.KeyCDNRetrieveAPICycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("AliveService.KeyCDNRetrieveAPICycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				KeyCDNRetrieveAPICycleMutex.ReleaseMutex();
			}
		}

		private void Alive(object state)
		{
			Thread IPInfoRetrieveWebCycleThread = new Thread(IPInfoRetrieveWebCycle);
			IPInfoRetrieveWebCycleThread.Start();

			Thread KeyCDNRetrieveAPICycleThread = new Thread(KeyCDNRetrieveAPICycle);
			KeyCDNRetrieveAPICycleThread.Start();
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
