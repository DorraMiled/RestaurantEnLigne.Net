using System.Text.Json;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Tp4Auth.Models
{
    public static class SessionExtensions
    {
        //enregistrer les objets dans la session
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        } 
        

        //lire les objets de la session
        public static T Get<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            if (string.IsNullOrEmpty(json))
            {
                return default(T);
            }
            else
            {
                return JsonSerializer.Deserialize<T>(json);
            }
        }
    
    }
}
