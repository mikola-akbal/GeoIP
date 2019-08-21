//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace GeoIP.Classes
//{
//	public static class Message
//	{
//		private static Mutex Mutex = new Mutex();
//		private const string FileName = "C:\\GeoIP\\Messages.txt";

//		public static void Write(string Author, string Message)
//		{
//			if (!Mutex.WaitOne())
//			{
//				return;
//			}

//			try
//			{
//				using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.OpenOrCreate))
//				{
//					FileStream.Seek(0, SeekOrigin.End);
//					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
//					{
//						await StreamWriter.WriteLineAsync(EntryGuid);
//					}
//				}
//			}
//			finally
//			{
//				Mutex.ReleaseMutex();
//			}
//		}
//	}
//}
