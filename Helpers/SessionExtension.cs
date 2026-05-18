using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Helpers
{
    public static class SessionExtentions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static S? GetObjectFromJson<S>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonConvert.DeserializeObject<S>(value);
        }
    }
}
