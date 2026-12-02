using Newtonsoft.Json;

namespace Models.Helpers;

public class JsonHelper
{
	public static string Serialize(object obj, Formatting format = Formatting.None)
	{
		string result = null;
		if (obj != null)
		{
			result = JsonConvert.SerializeObject(obj, format);
		}
		return result;
	}

	public static T Deserialize<T>(string json)
	{
		object obj = null;
		if (!string.IsNullOrEmpty(json))
		{
			obj = JsonConvert.DeserializeObject<T>(json);
		}
		return (T)obj;
	}
}
