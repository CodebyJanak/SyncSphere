using System.Threading.Tasks;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using SyncSphere.Services;

namespace SyncSphere.Security
{
    public class OAuthAuthorizationProvider : OAuthAuthorizationServerProvider
    {
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
            return Task.FromResult(0);
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var user = await AuthenticationService.ValidateCredentialsAsync(context.UserName, context.Password);
            if (user == null)
            {
                context.SetError("invalid_grant", "The email or password is invalid.");
                return;
            }

            var identity = AuthenticationService.CreateClaimsIdentity(user, OAuthDefaults.AuthenticationType);
            context.Validated(new AuthenticationTicket(identity, new AuthenticationProperties()));
        }
    }
}
