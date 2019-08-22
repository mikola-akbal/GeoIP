using System.Net.Http;
using System.Threading.Tasks;

namespace GeoIP.Classes
{
	public static class HttpClient
	{
		private static readonly System.Net.Http.HttpClient Client = GetHttpClient();

		private static System.Net.Http.HttpClient GetHttpClient()
		{
			HttpClientHandler HttpClientHandler = new HttpClientHandler();
			HttpClientHandler.MaxConnectionsPerServer = 1024;

			return new System.Net.Http.HttpClient(HttpClientHandler);
		}

		public static async Task<HttpResponseMessage> SendAsync(HttpRequestMessage HttpRequestMessage)
		{
			return await Client.SendAsync(HttpRequestMessage);
		}
	}
}
