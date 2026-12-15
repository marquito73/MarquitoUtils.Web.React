using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Distributed;
using System.Security.Cryptography;

namespace MarquitoUtils.Web.React.Session
{
    /// <summary>
    /// Stores authentication tickets server-side so logout invalidates existing cookies.
    /// </summary>
    public class SessionTicketStore(IDistributedCache cache) : ITicketStore
    {
        public async Task<string> StoreAsync(AuthenticationTicket ticket)
        {
            string key = "WattCRM.Auth." + Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await this.RenewAsync(key, ticket);
            return key;
        }

        public Task RenewAsync(string key, AuthenticationTicket ticket)
        {
            DateTimeOffset expires = ticket.Properties.ExpiresUtc
                ?? throw new InvalidOperationException("Authentication tickets must have an expiration time.");
            return cache.SetAsync(key, TicketSerializer.Default.Serialize(ticket),
                new DistributedCacheEntryOptions { AbsoluteExpiration = expires });
        }

        public async Task<AuthenticationTicket?> RetrieveAsync(string key)
        {
            byte[]? data = await cache.GetAsync(key);
            return data == null ? null : TicketSerializer.Default.Deserialize(data);
        }

        public Task RemoveAsync(string key) => cache.RemoveAsync(key);
    }
}
