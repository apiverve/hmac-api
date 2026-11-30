using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.HMACGenerator
{
    /// <summary>
    /// Query options for the HMAC Generator API
    /// </summary>
    public class HMACGeneratorQueryOptions
    {
        /// <summary>
        /// The message to sign
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>
        /// The secret key for HMAC generation
        /// </summary>
        [JsonProperty("secret")]
        public string Secret { get; set; }

        /// <summary>
        /// Hash algorithm to use
        /// </summary>
        [JsonProperty("algorithm")]
        public string Algorithm { get; set; }

        /// <summary>
        /// Output encoding format
        /// </summary>
        [JsonProperty("encoding")]
        public string Encoding { get; set; }

        /// <summary>
        /// How the secret is encoded. Use base64 for Svix / Standard Webhooks keys (a leading whsec_ is stripped) and hex for binary keys such as chained AWS SigV4 keys. Stripe and GitHub secrets are plain utf8, whsec_ prefix included
        /// </summary>
        [JsonProperty("secretEncoding")]
        public string SecretEncoding { get; set; }

        /// <summary>
        /// Optional signature received with a webhook. When sent, the response adds matches (timing-safe compare in the chosen encoding). Prefixes like sha256=, v1, and Svix space-separated lists are accepted
        /// </summary>
        [JsonProperty("signature")]
        public string Signature { get; set; }
    }
}
