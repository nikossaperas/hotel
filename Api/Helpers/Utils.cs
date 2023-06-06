using Newtonsoft.Json;

namespace Api.Helpers
{
	public static class Utils
	{
		public static T Clone<T>(T patron) where T:class
		{
			string jsonString = JsonConvert.SerializeObject(patron);
			return JsonConvert.DeserializeObject<T>(jsonString);
		}
	}
}

