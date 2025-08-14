using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace AzureBlobStorage.Services
{
    public class KeyVaultService
    {
        private readonly SecretClient _secretClient;
        public KeyVaultService(string clientId, string clientSecret, string tenantId, string keyVaultUri)
        {
            var creds = new ClientSecretCredential(tenantId, clientId, clientSecret);
            _secretClient = new SecretClient(new Uri(keyVaultUri), creds);
        }

        public string GetConnectionString(string secretName)
        {
            return _secretClient.GetSecret(secretName).Value.Value;
        }
    }
}
