/* Code generated for API Clients. DO NOT EDIT. */


using System;
using System.Runtime;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NgrokApi
{
    public class PersonalAccessTokenUpdate : HasId
    {
        // <summary>
        // unique identifier of the access token to update
        // </summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        // <summary>
        // human-readable description of this token. Optional, max 255 bytes.
        // </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        // <summary>
        // replaces the token's scopes. Omit to keep them.
        // </summary>
        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }
        // <summary>
        // replaces the token's acl rules. Omit to keep them. An empty list removes the
        // acl.
        // </summary>
        [JsonProperty("acl")]
        public List<string> Acl { get; set; }

        public override string ToString()
        {
            return $"PersonalAccessTokenUpdate Id={ Id }  Description={ Description }  Scopes={ Scopes }  Acl={ Acl } ";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Id?.GetHashCode() ?? 0);

                hash = hash * 23 + (Description?.GetHashCode() ?? 0);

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
            var other = (PersonalAccessTokenUpdate)obj;
            return (
                 this.Id == other.Id
                && this.Description == other.Description
                && this.Scopes == other.Scopes
                && this.Acl == other.Acl
            );
        }

    }
}
