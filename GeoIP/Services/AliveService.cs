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

		/* Флаги, которыми включай и выключай получение сведений в циклах
		*/
		private bool IPInfoWebCycleEnabled = true;
		private bool KeyCDNAPICycleEnabled = true;
		private bool KeyCDNWebCycleEnabled = true;







		public Task StartAsync(CancellationToken cancellationToken)
		{
			Timer = new Timer(Alive, null, TimeSpan.Zero, TimeSpan.FromSeconds(15));
			return Task.CompletedTask;
		}









		private static Mutex IPInfoWebCycleMutex = new Mutex();

		private static void IPInfoWebCycle()
		{
			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

			if (!IPInfoWebCycleMutex.WaitOne(0))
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
				Message.Write("AliveService.IPInfoWebCycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("AliveService.IPInfoWebCycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				IPInfoWebCycleMutex.ReleaseMutex();
			}
		}









		private static Mutex KeyCDNAPICycleMutex = new Mutex();

		private static void KeyCDNAPICycle()
		{
			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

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
				Message.Write("AliveService.KeyCDNAPICycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("AliveService.KeyCDNAPICycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				KeyCDNAPICycleMutex.ReleaseMutex();
			}
		}







		private static Mutex KeyCDNWebCycleMutex = new Mutex();

		private static void KeyCDNWebCycle()
		{
			Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;

			if (!KeyCDNWebCycleMutex.WaitOne(0))
			{
				return;
			}

			try
			{
				Task Task = Classes.IPv4.KeyCDN.RetrieveWebCycle();
				Task.Wait();
			}
			catch (Exception Exception)
			{
				Message.Write("AliveService.KeyCDNWebCycle", $"Exception. Type = {Exception.GetType().Name}. Message = \"{Exception.Message}\".");
				if (Exception.InnerException != null)
				{
					Message.Write("AliveService.KeyCDNWebCycle", $"InnerException. Type = {Exception.InnerException.GetType().Name}. Message = \"{Exception.InnerException.Message}\".");
				}
			}
			finally
			{
				KeyCDNWebCycleMutex.ReleaseMutex();
			}
		}









		private void Alive(object state)
		{
			if (IPInfoWebCycleEnabled)
			{
				Thread IPInfoWebCycleThread = new Thread(IPInfoWebCycle);
				IPInfoWebCycleThread.Start();
			}

			if (KeyCDNAPICycleEnabled)
			{
				Thread KeyCDNAPICycleThread = new Thread(KeyCDNAPICycle);
				KeyCDNAPICycleThread.Start();
			}

			if (KeyCDNWebCycleEnabled)
			{
				Thread KeyCDNWebCycleThread = new Thread(KeyCDNWebCycle);
				KeyCDNWebCycleThread.Start();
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
