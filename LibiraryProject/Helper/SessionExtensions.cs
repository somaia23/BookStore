using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace LibiraryProject.Helpers
{
    public static class SessionExtensions
    {
        // تخزين Object في السيشن كـ JSON
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // استرجاع Object من السيشن
        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
