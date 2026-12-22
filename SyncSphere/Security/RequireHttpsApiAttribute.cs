using System;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace SyncSphere.Security
{
    public class RequireHttpsApiAttribute : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (!string.Equals(actionContext.Request.RequestUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Forbidden);
            }
        }
    }
}