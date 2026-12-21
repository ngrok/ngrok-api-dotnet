/* Code generated for API Clients. DO NOT EDIT. */


using System;
using System.Runtime;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NgrokApi
{
    public class PersonalAccessTokenCreate
    {
        // <summary>
        // human-readable description of this token. Optional, max 255 bytes.
        // </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        // <summary>
        // optional expiration time for this token. If unset the token does not expire.
        // </summary>
        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }
        // <summary>
        // scopes this token can use, for example <c>["endpoints:read"]</c>. Each must be a
        // scope you can grant.
        // </summary>
        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }
        // <summary>
        // optional rules that limit what this token can reach. <c>bind:</c> rules limit
        // the endpoints its agent can start. <c>connect:</c> rules limit the private
        // endpoints it can dial, for example <c>connect:*.staging.internal</c>.
        // <c>traffic_policy:deny</c> stops its agent from setting a Traffic Policy. The
        // acl doesn't limit the API calls the token's scopes allow.
        // </summary>
        [JsonProperty("acl")]
        public List<string> Acl { get; set; }

        public override string ToString()
        {
            return $"PersonalAccessTokenCreate Description={ Description }  ExpiresAt={ ExpiresAt }  Scopes={ Scopes }  Acl={ Acl } ";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Description?.GetHashCode() ?? 0);

                hash = hash * 23 + (ExpiresAt?.GetHashCode() ?? 0);

                hash = hash * 23 + (Scopes?.GetHashCode() ?? 0);

                hash = hash * 23 + (Acl?.GetHashCode() ?? 0);

                return hash;
            }
        }


        public override bool Equals(object obj)
        {
            if ((obj == null) || !this.GetType().Equals(obj.GetType()))
            {
                return false;
            }
            var other = (PersonalAccessTokenCreate)obj;
            return (
                 this.Description == other.Description
                && this.ExpiresAt == other.ExpiresAt
                && this.Scopes == other.Scopes
                && this.Acl == other.Acl
            );
        }

    }
}
