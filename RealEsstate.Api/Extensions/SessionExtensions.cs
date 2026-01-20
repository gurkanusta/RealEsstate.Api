using Microsoft.AspNetCore.Http;

namespace RealEsstate.Api.Extensions
{
    public static class SessionExtensions
    {
        private const string JwtKey = "jwt";

        public static void SetJwtToken(this ISession session, string token)
        {
            session.SetString(JwtKey, token);
        }

        public static string? GetJwtToken(this ISession session)
        {
            return session.GetString(JwtKey);
        }

        public static void RemoveJwtToken(this ISession session)
        {
            session.Remove(JwtKey);
        }

        public static bool IsAuthenticated(this ISession session)
        {
            return !string.IsNullOrEmpty(session.GetJwtToken());
        }
    }
}
