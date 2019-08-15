using GeoIP.Models;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GeoIP.Services
{
	internal class BackgroundServices : IHostedService, IDisposable
	{
		private Timer Timer;

		/* Флаги, которыми включай и выключай получение сведений в циклах
		*/
		private bool IPInfoWebCycleEnabled = true;
		private bool KeyCDNWebCycleEnabled = true;
		private bool KeyCDNAPICycleEnabled = true;













		public Task StartAsync(CancellationToken cancellationToken)
		{
			Classes.IPv4.IPInfoWebCycle.Initialize();
			Classes.IPv4.KeyCDNWebCycle.Initialize();

			Timer = new Timer(Alive, null, TimeSpan.Zero, TimeSpan.FromSeconds(30));
			return Task.CompletedTask;
		}









		private static Mutex KeyCDNAPICycleMutex = new Mutex();

		private static void KeyCDNAPICycle()
		{
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (!KeyCDNAPICycleMutex.WaitOne(0))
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
				Message.Write("BackgroundServices.KeyCDNAPICycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("BackgroundServices.KeyCDNAPICycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				KeyCDNAPICycleMutex.ReleaseMutex();
			}
		}









		private void Alive(object state)
		{
			Thread.CurrentThread.Priority = ThreadPriority.Lowest;

			if (IPInfoWebCycleEnabled)
			{
				Classes.IPv4.IPInfoWebCycle.Alive();
			}

			if (KeyCDNWebCycleEnabled)
			{
				Classes.IPv4.KeyCDNWebCycle.Alive();
			}

			if (KeyCDNAPICycleEnabled)
			{
				Thread KeyCDNAPICycleThread = new Thread(KeyCDNAPICycle);
				KeyCDNAPICycleThread.Start();
			}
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
