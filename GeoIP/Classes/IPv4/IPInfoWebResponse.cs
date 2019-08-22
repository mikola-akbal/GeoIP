using System;
using System.IO;
using System.Threading;

namespace GeoIP.Classes.IPv4
{
	public class IPInfoWebResponse
	{
		public UInt32 Address;
		public string Response;

		private const string Path = "C:\\GeoIP\\IPInfoWebResponses\\";

		private static Mutex Mutex = new Mutex();
		private const string DirectoryFileName = Path + "Directory";

		/* Длина записи в файле Directory - 36 байт Guid-а и 2 байта 0x0D0A
		*/
		private const Int64 DirectoryRecordLength = 38;

		// Сохраняет адрес и ответ в хранилище
		public static void Save(UInt32 Address, string Response)
		{
			/* Guid в форме a2b5b83c-359c-4564-9779-74d56122d21c,
			 * используемый для идентификации этой записи
			*/
			string EntryGuid = Guid.NewGuid().ToString();

			// Имя файла, содержащего Address
			string AddressFileName = Path + EntryGuid + ".Address";

			using (FileStream FileStream = File.Open(AddressFileName, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				byte[] AddressBytes = BitConverter.GetBytes(Address);
				FileStream.Write(AddressBytes, 0, 4);
			}

			// Имя файла, содержащего Response
			string ResponseFileName = Path + EntryGuid + ".Response";

			using (FileStream FileStream = File.Open(ResponseFileName, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				using (StreamWriter StreamWriter = new StreamWriter(FileStream))
				{
					StreamWriter.Write(Response);
				}
			}

			Mutex.WaitOne();

			try
			{
				using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.Append, FileAccess.Write, FileShare.None))
				{
					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
					{
						StreamWriter.WriteLine(EntryGuid);
					}
				}
			}
			finally
			{
				Mutex.ReleaseMutex();
			}
		}

		/* Извлекает из хранилища адрес и ответ
		 * Возвращает null, если хранилище пустое
		*/
		public static IPInfoWebResponse Retrieve()
		{
			if (!File.Exists(DirectoryFileName))
			{
				return null;
			}

			FileInfo FileInfo = new FileInfo(DirectoryFileName);
			if (FileInfo.Length == 0)
			{
				return null;
			}

			string EntryGuid;

			Mutex.WaitOne();

			try
			{
				using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
				{
					if (FileStream.Length == 0)
					{
						return null;
					}

					/* Длина файла Directory должна быть кратна 38 байтам -
					 * 36 байт Guid-а и 2 байта 0x0D0A
					*/
					if (FileStream.Length % DirectoryRecordLength != 0)
					{
						Message.Write("Retrieve()", "Directory.Length % 38 != 0. Обрезаем до кратного.");

						Int64 TruncatedLength = (FileStream.Length / DirectoryRecordLength) * DirectoryRecordLength;
						FileStream.SetLength(TruncatedLength);

						if (TruncatedLength == 0)
						{
							return null;
						}
					}

					/* Для быстроты извлекаем по принципу стека -
					 * берём последнюю записанную строку и обрезаем длину файла
					*/
					Int64 LastLineOffset = FileStream.Length - DirectoryRecordLength;

					FileStream.Seek(LastLineOffset, SeekOrigin.Begin);

					using (StreamReader StreamReader = new StreamReader(FileStream))
					{
						EntryGuid = StreamReader.ReadLine();
						FileStream.SetLength(LastLineOffset);
					}
				}
			}
			finally
			{
				Mutex.ReleaseMutex();
			}

			IPInfoWebResponse IPInfoWebResponse = new IPInfoWebResponse();

			// Имя файла, содержащего Address
			string AddressFileName = Path + EntryGuid + ".Address";

			using (FileStream FileStream = File.Open(AddressFileName, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				byte[] AddressBytes = new byte[4];
				FileStream.Read(AddressBytes, 0, 4);
				IPInfoWebResponse.Address = BitConverter.ToUInt32(AddressBytes);
			}

			File.Delete(AddressFileName);

			// Имя файла, содержащего Response
			string ResponseFileName = Path + EntryGuid + ".Response";

			using (FileStream FileStream = File.Open(ResponseFileName, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				using (StreamReader StreamReader = new StreamReader(FileStream))
				{
					IPInfoWebResponse.Response = StreamReader.ReadToEnd();
				}
			}

			File.Delete(ResponseFileName);

			return IPInfoWebResponse;
		}

		/* Возвращает количество IPInfoWebResponse в папке
		*/
		public static UInt64 Count()
		{
			if (!File.Exists(DirectoryFileName))
			{
				return 0;
			}

			FileInfo FileInfo = new FileInfo(DirectoryFileName);
			return (UInt64)FileInfo.Length / DirectoryRecordLength;
		}

		/* Почистить папку
		 * При выключении процесса всегда остаюцца неучтённые в Directory файлы
		 * Эта функция их удаляет
		*/
		public static void Clean()
		{
			Mutex.WaitOne();

			bool FileExists = File.Exists(DirectoryFileName);

			try
			{
				string Directory = "";

				if (File.Exists(DirectoryFileName))
				{
					using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.Open, FileAccess.Read, FileShare.None))
					{
						using (StreamReader StreamReader = new StreamReader(FileStream))
						{
							Directory = StreamReader.ReadToEnd();
						}
					}
				}

				DirectoryInfo DirectoryInfo = new DirectoryInfo(Path);
				FileInfo[] FileInfos = DirectoryInfo.GetFiles();

				foreach (FileInfo FileInfo in FileInfos)
				{
					if (FileInfo.Name == "Directory")
					{
						continue;
					}

					if (FileInfo.Extension != ".Address" && FileInfo.Extension != ".Response")
					{
						continue;
					}

					/* Длина имени файла - Guid.Address или Guid.Response
					 * 36 байт Guid и 8 или 9 байт расширения
					*/
					if (FileInfo.Name.Length != (36 + 8) && FileInfo.Name.Length != (36 + 9))
					{
						continue;
					}

					string Guid = FileInfo.Name.Substring(0, 36);

					if (Directory.IndexOf(Guid) < 0)
					{
						File.Delete(Path + FileInfo.Name);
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
