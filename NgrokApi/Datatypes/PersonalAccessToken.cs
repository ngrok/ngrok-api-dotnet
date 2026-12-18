/* Code generated for API Clients. DO NOT EDIT. */


using System;
using System.Runtime;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NgrokApi
{
    public class PersonalAccessToken : HasId
    {
        // <summary>
        // unique identifier of the access token
        // </summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        // <summary>
        // URI of this access token API resource
        // </summary>
        [JsonProperty("uri")]
        public Uri Uri { get; set; }
        // <summary>
        // human-readable description of this token
        // </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        // <summary>
        // opaque bearer token secret. <strong>Only present in the Create
        // response.</strong>
        // </summary>
        [JsonProperty("token")]
        public string Token { get; set; }
        // <summary>
        // timestamp when the token was created, RFC 3339 format
        // </summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        // <summary>
        // optional expiration time, RFC 3339 format. Omitted if the token does not expire.
        // </summary>
        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }
        // <summary>
        // optional timestamp when the token was revoked, RFC 3339 format. Omitted if not
        // revoked.
        // </summary>
        [JsonProperty("revoked_at")]
        public string RevokedAt { get; set; }
        // <summary>
        // scopes this token was granted. Effective access is also limited by the owner's
        // current role.
        // </summary>
        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }
        // <summary>
        // rules that limit what this token can reach. Empty if the token has no acl.
        // </summary>
        [JsonProperty("acl")]
        public List<string> Acl { get; set; }

        public override string ToString()
        {
            return $"PersonalAccessToken Id={ Id }  Uri={ Uri }  Description={ Description }  Token={ Token }  CreatedAt={ CreatedAt }  ExpiresAt={ ExpiresAt }  RevokedAt={ RevokedAt }  Scopes={ Scopes }  Acl={ Acl } ";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Id?.GetHashCode() ?? 0);

                hash = hash * 23 + (Uri?.GetHashCode() ?? 0);

                hash = hash * 23 + (Description?.GetHashCode() ?? 0);

                hash = hash * 23 + (Token?.GetHashCode() ?? 0);

                hash = hash * 23 + (CreatedAt?.GetHashCode() ?? 0);

                hash = hash * 23 + (ExpiresAt?.GetHashCode() ?? 0);

                hash = hash * 23 + (RevokedAt?.GetHashCode() ?? 0);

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
            var other = (PersonalAccessToken)obj;
            return (
                 this.Id == other.Id
                && this.Uri == other.Uri
                && this.Description == other.Description
                && this.Token == other.Token
                && this.CreatedAt == other.CreatedAt
                && this.ExpiresAt == other.ExpiresAt
                && this.RevokedAt == other.RevokedAt
                && this.Scopes == other.Scopes
                && this.Acl == other.Acl
            );
        }

    }
}
