using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace AbraqNurseryUI.Extensions
{
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            var serialized = JsonSerializer.Serialize(value);
            session.SetString(key, serialized);
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var serialized = session.GetString(key);
            return serialized is null ? default : JsonSerializer.Deserialize<T>(serialized);
        }
    }
}
