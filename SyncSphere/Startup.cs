using System;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using Owin;
using SyncSphere.Security;

[assembly: OwinStartup(typeof(SyncSphere.Startup))]

namespace SyncSphere
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = CookieAuthenticationDefaults.AuthenticationType,
                CookieName = "SyncSphere.Auth",
                CookieHttpOnly = true,
                CookieSecure = CookieSecureOption.Always,
                CookieSameSite = SameSiteMode.Lax,
                LoginPath = new PathString("/Account/Login"),
                ExpireTimeSpan = AuthenticationSettings.CookieLifetime,
                SlidingExpiration = true,
                Provider = new CookieAuthenticationProvider
                {
                    OnApplyRedirect = context =>
                    {
                        if (context.Request.Path.StartsWithSegments(new PathString("/api")))
                        {
                            return;
                        }

                        var redirectPath = context.Request.User.Identity.IsAuthenticated
                            ? context.Request.PathBase + "/Account/AccessDenied"
                            : context.RedirectUri;
                        context.Response.Redirect(redirectPath);
                    }
                }
            });

            app.UseOAuthBearerAuthentication(new OAuthBearerAuthenticationOptions());

            app.UseOAuthAuthorizationServer(new OAuthAuthorizationServerOptions
            {
                TokenEndpointPath = new PathString("/api/auth/login"),
                Provider = new OAuthAuthorizationProvider(),
                AccessTokenExpireTimeSpan = AuthenticationSettings.AccessTokenLifetime,
                AllowInsecureHttp = false
            });
        }
    }
}
