using System.IO;
using System.Threading;

namespace GeoIP.Classes
{
	public static class Debug
	{
		private static Mutex Mutex = new Mutex();
		private const string FileName = "C:\\GeoIP\\Debug.txt";

		public static void Write(string Message)
		{
			Mutex.WaitOne();

			try
			{
				using (FileStream FileStream = File.Open(FileName, FileMode.Append, FileAccess.Write, FileShare.Read))
				{
					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
					{
						StreamWriter.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}. " + Message);
					}
				}
			}
			finally
			{
				Mutex.ReleaseMutex();
			}
		}
	}
}
