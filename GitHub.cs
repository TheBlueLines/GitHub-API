using System.Text.Json;

namespace TTMC.GitHub
{
	public class GitHub
	{
		private HttpClient client;
		public readonly string owner;
		public readonly string repo;
		public GitHub(string owner, string repo)
		{
			this.owner = owner;
			this.repo = repo;
			client = new()
			{
				BaseAddress = new Uri("https://api.github.com")
			};
			client.DefaultRequestHeaders.UserAgent.ParseAdd("TTMC");
		}
		public List<Release> Releases()
		{
			string json = client.GetStringAsync($"repos/{owner}/{repo}/releases").Result;
			return Deserialize<List<Release>>(json);
		}
		public Release LatestRelease()
		{
			string json = client.GetStringAsync($"repos/{owner}/{repo}/releases/latest").Result;
			return Deserialize<Release>(json);
		}
		public static T Deserialize<T>(string json)
		{
			if (json.StartsWith('{') && json.EndsWith('}'))
			{
				Error? error = JsonSerializer.Deserialize<Error>(json);
				if (error != null && !string.IsNullOrEmpty(error.message))
				{
					throw new Exception(error.message);
				}
			}
			T? nzx = JsonSerializer.Deserialize<T>(json);
			if (nzx != null)
			{
				return nzx;
			}
			throw new Exception("Unknown Error");
		}
	}
}