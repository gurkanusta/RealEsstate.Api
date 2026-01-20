namespace RealEsstate.Api.Services
{
    public static class ApiEndpoints
    {
        public const string BaseUrl = "https://localhost:7046";
        
        public static class Auth
        {
            public const string Login = "/api/auth/login";
        }
        
        public static class Listings
        {
            public const string GetAll = "/api/listings";
            public const string GetById = "/api/listings/{0}";
            public const string Create = "/api/listings";
            public const string Update = "/api/listings/{0}";
            public const string Delete = "/api/listings/{0}";
        }
    }
}
