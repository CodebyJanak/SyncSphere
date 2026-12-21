using System;
using System.Configuration;
using System.Net;
using System.Web.Mvc;

namespace SyncSphere.Security
{
    public class RequireHttpsMvcAttribute : RequireHttpsAttribute
    {
        protected override void HandleNonHttpsRequest(AuthorizationContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            if (!string.Equals(request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(request.HttpMethod, "HEAD", StringComparison.OrdinalIgnoreCase))
            {
                filterContext.Result = new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                return;
            }

            var configuredPort = ConfigurationManager.AppSettings["authentication:httpsPort"];
            int httpsPort;
            if (!int.TryParse(configuredPort, out httpsPort) || httpsPort < 1 || httpsPort > 65535)
            {
                httpsPort = 443;
            }

            var secureUrl = new UriBuilder(request.Url)
            {
                Scheme = Uri.UriSchemeHttps,
                Port = httpsPort
            };

            filterContext.Result = new RedirectResult(secureUrl.Uri.AbsoluteUri);
        }
    }
}
