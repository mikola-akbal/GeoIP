using GeoIP.Models;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GeoIP.Classes.IPv4
{
	public class IPInfoWebResponse
	{
		public UInt32 Address;
		public string Response;

		private const string Path = "C:\\GeoIP\\IPInfoWebResponses\\";

		private static Mutex Mutex = new Mutex();
		private const string DirectoryFileName = Path + "Directory";

		// Сохраняет адрес и ответ в хранилище
		public static async Task Save(UInt32 Address, string Response)
		{
			/* Guid в форме a2b5b83c-359c-4564-9779-74d56122d21c,
			 * используемый для идентификации этой записи
			*/
			string EntryGuid = Guid.NewGuid().ToString();

			// Имя файла, содержащего Address
			string AddressFileName = Path + EntryGuid + ".Address";

			using (FileStream FileStream = File.Open(AddressFileName, FileMode.CreateNew))
			{
				byte[] AddressBytes = BitConverter.GetBytes(Address);
				await FileStream.WriteAsync(AddressBytes, 0, 4);
			}

			// Имя файла, содержащего Response
			string ResponseFileName = Path + EntryGuid + ".Response";

			using (StreamWriter StreamWriter = File.CreateText(ResponseFileName))
			{
				await StreamWriter.WriteAsync(Response);
			}

			if (!Mutex.WaitOne())
			{
				await Message.WriteAsync("IPInfoWebResponse.Save()", "Не удалось занять мьютекс");
				return;
			}

			try
			{
				using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.OpenOrCreate))
				{
					FileStream.Seek(0, SeekOrigin.End);
					using (StreamWriter StreamWriter = new StreamWriter(FileStream))
					{
						await StreamWriter.WriteLineAsync(EntryGuid);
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
		public static async Task<IPInfoWebResponse> Retrieve()
		{
			string EntryGuid;

			if (!Mutex.WaitOne())
			{
				await Message.WriteAsync("IPInfoWebResponse.Retrieve()", "Не удалось занять мьютекс");
				return null;
			}

			try
			{
				using (FileStream FileStream = File.Open(DirectoryFileName, FileMode.OpenOrCreate))
				{
					if (FileStream.Length == 0)
					{
						return null;
					}

					/* Длина файла Directory должна быть кратна 38 байтам -
					 * 36 байт Guid-а и 2 байта 0x0D0A
					*/
					if (FileStream.Length % 38 != 0)
					{
						await Message.WriteAsync("IPInfoWebResponse.Retrieve()", "Directory.Length % 38 != 0. Обрезаем до кратного.");

						Int64 TruncatedLength = (FileStream.Length / 38) * 38;
						FileStream.SetLength(TruncatedLength);

						if (TruncatedLength == 0)
						{
							return null;
						}
					}

					/* Для быстроты извлекаем по принципу стека -
					 * берём последнюю записанную строку и обрезаем длину файла
					*/
					Int64 LastLineOffset = FileStream.Length - 38;

					FileStream.Seek(LastLineOffset, SeekOrigin.Begin);

					using (StreamReader StreamReader = new StreamReader(FileStream))
					{
						EntryGuid = await StreamReader.ReadLineAsync();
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

			using (FileStream FileStream = File.Open(AddressFileName, FileMode.Open))
			{
				byte[] AddressBytes = new byte[4];
				await FileStream.ReadAsync(AddressBytes, 0, 4);
				IPInfoWebResponse.Address = BitConverter.ToUInt32(AddressBytes);
			}

			File.Delete(AddressFileName);

			// Имя файла, содержащего Response
			string ResponseFileName = Path + EntryGuid + ".Response";

			using (StreamReader StreamReader = File.OpenText(ResponseFileName))
			{
				IPInfoWebResponse.Response = await StreamReader.ReadToEndAsync();
			}

			File.Delete(ResponseFileName);

			return IPInfoWebResponse;
		}
	}
}
