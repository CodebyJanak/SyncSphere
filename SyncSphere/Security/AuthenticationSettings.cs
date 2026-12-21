using System;

namespace SyncSphere.Security
{
    public static class AuthenticationSettings
    {
        public static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(20);
        public static readonly TimeSpan CookieLifetime = TimeSpan.FromMinutes(30);
    }
}
