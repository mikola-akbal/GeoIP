using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace GeoIP.Classes
{
	public static class Message
	{
		private static Mutex Mutex = new Mutex();
		private const string FileName = "C:\\GeoIP\\Messages.txt";

		public static void Write(string Author, string Message)
		{
			Mutex.WaitOne();

			try
			{
				using (FileStream FileStream = File.Open(FileName, FileMode.Append, FileAccess.Write, FileShare.Read))
				{
					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
					{
						StreamWriter.WriteLine("-----------------------------------------------------------------------------------------------------------------------------------------------");
						StreamWriter.WriteLine(DateTime.UtcNow.ToLocalTime());
						StreamWriter.WriteLine("-----------------------------------------------------------------------------------------------------------------------------------------------");
						StreamWriter.WriteLine(Author);
						StreamWriter.WriteLine("-----------------------------------------------------------------------------------------------------------------------------------------------");
						StreamWriter.WriteLine(Message);
						StreamWriter.WriteLine();
						StreamWriter.WriteLine();
						StreamWriter.WriteLine();
						StreamWriter.WriteLine();
						StreamWriter.WriteLine();
					}
				}
			}
			finally
			{
				Mutex.ReleaseMutex();
			}
		}

		public static async Task WriteAsync(string Author, string Message)
		{
			Mutex.WaitOne();

			try
			{
				using (FileStream FileStream = File.Open(FileName, FileMode.Append, FileAccess.Write, FileShare.Read))
				{
					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
					{
						await StreamWriter.WriteLineAsync("-----------------------------------------------------------------------------------------------------------------------------------------------");
						await StreamWriter.WriteLineAsync(DateTime.UtcNow.ToLocalTime().ToString());
						await StreamWriter.WriteLineAsync("-----------------------------------------------------------------------------------------------------------------------------------------------");
						await StreamWriter.WriteLineAsync(Author);
						await StreamWriter.WriteLineAsync("-----------------------------------------------------------------------------------------------------------------------------------------------");
						await StreamWriter.WriteLineAsync(Message);
						await StreamWriter.WriteLineAsync();
						await StreamWriter.WriteLineAsync();
						await StreamWriter.WriteLineAsync();
						await StreamWriter.WriteLineAsync();
						await StreamWriter.WriteLineAsync();
					}
				}
			}
			finally
			{
				Mutex.ReleaseMutex();
			}
		}

		public static void WriteException(string Author, Exception Exception)
		{
			Exception CurrentException = Exception;
			UInt64 StackIndex = 0;
			while (CurrentException != null)
			{
				Message.Write(Author, $"Thread {Thread.CurrentThread.ManagedThreadId}\r\nException\r\nStackIndex {StackIndex}\r\nType = {Exception.GetType().Name}\r\nMessage =\r\n{Exception.Message}\".\r\nStackTrace = \"{Exception.StackTrace}");

				CurrentException = CurrentException.InnerException;
				StackIndex++;
			}
		}

		public static void WriteDbUpdateException(string Author, DbUpdateException DbUpdateException)
		{
			string message = $"Thread {Thread.CurrentThread.ManagedThreadId}\r\nDbUpdateException\r\nEntries.Count = {DbUpdateException.Entries.Count}";

			if (DbUpdateException.Entries.Count > 0)
			{
				message += $"\r\nEntries:\r\n";

				UInt32 Index = 0;
				foreach (var Entry in DbUpdateException.Entries)
				{
					message += $"Entry {Index}. Type = {Entry.Entity.GetType().Name}\r\n";
					Index++;
				}
			}

			Message.Write(Author, message);
		}
	}
}
