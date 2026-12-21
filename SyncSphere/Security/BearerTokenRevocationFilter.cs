using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using SyncSphere.Data;

namespace SyncSphere.Security
{
    public class BearerTokenRevocationFilter : AuthorizationFilterAttribute
    {
        public override async Task OnAuthorizationAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            var authorization = actionContext.Request.Headers.Authorization;
            var principal = actionContext.RequestContext.Principal;

            if (authorization == null || !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
            {
                return;
            }

            var tokenHash = TokenHashing.ComputeSha256(authorization.Parameter);
            using (var context = new ApplicationDbContext())
            {
                var isRevoked = await context.RevokedAccessTokens
                    .AnyAsync(token => token.TokenHash == tokenHash && token.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);

                if (isRevoked)
                {
                    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized);
                }
            }
        }
    }
}
