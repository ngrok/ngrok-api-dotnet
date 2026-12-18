/* Code generated for API Clients. DO NOT EDIT. */


using System;
using System.Runtime;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NgrokApi
{
    public class SshCredentialCreate
    {
        // <summary>
        // human-readable description of who or what will use the ssh credential to
        // authenticate. Optional, max 255 bytes.
        // </summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        // <summary>
        // arbitrary user-defined machine-readable data of this ssh credential. Optional,
        // max 4096 bytes.
        // </summary>
        [JsonProperty("metadata")]
        public string Metadata { get; set; }
        // <summary>
        // optional list of ACL rules. If unspecified, the credential will have no
        // restrictions. ACL rules include the <c>bind</c> rule and the
        // <c>traffic_policy:deny</c> rule. The <c>bind</c> rule allows the caller to
        // restrict what domains, addresses, and labels the token is allowed to bind. For
        // example, to allow the token to open a tunnel on example.ngrok.io your ACL would
        // include the rule <c>bind:example.ngrok.io</c>. Bind rules for domains may
        // specify a leading wildcard to match multiple domains with a common suffix. For
        // example, you may specify a rule of <c>bind:*.example.com</c> which will allow
        // <c>x.example.com</c>, <c>y.example.com</c>, <c>*.example.com</c>, etc. Bind
        // rules for labels may specify a wildcard key and/or value to match multiple
        // labels. For example, you may specify a rule of <c>bind:*=example</c> which will
        // allow <c>x=example</c>, <c>y=example</c>, etc. The <c>traffic_policy:deny</c>
        // rule stops the token from setting a Traffic Policy on its agent endpoints.
        // Without it, an agent can use a Traffic Policy to forward traffic to any other
        // endpoint in the account. This is true even when <c>bind</c> rules restrict the
        // endpoints it can create. A rule of <c>'*'</c> permits all binds. It does not
        // override <c>traffic_policy:deny</c>.
        // </summary>
        [JsonProperty("acl")]
        public List<string> Acl { get; set; }
        // <summary>
        // the PEM-encoded public key of the SSH keypair that will be used to authenticate
        // </summary>
        [JsonProperty("public_key")]
        public string PublicKey { get; set; }
        // <summary>
        // If supplied at credential creation, ownership will be assigned to the specified
        // User or Bot. Only admins may specify an owner other than themselves. Defaults to
        // the authenticated User or Bot.
        // </summary>
        [JsonProperty("owner_id")]
        public string OwnerId { get; set; }

        public override string ToString()
        {
            return $"SshCredentialCreate Description={ Description }  Metadata={ Metadata }  Acl={ Acl }  PublicKey={ PublicKey }  OwnerId={ OwnerId } ";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Description?.GetHashCode() ?? 0);

                hash = hash * 23 + (Metadata?.GetHashCode() ?? 0);

                hash = hash * 23 + (Acl?.GetHashCode() ?? 0);

                hash = hash * 23 + (PublicKey?.GetHashCode() ?? 0);

                hash = hash * 23 + (OwnerId?.GetHashCode() ?? 0);

                return hash;
            }
        }


        public override bool Equals(object obj)
        {
            if ((obj == null) || !this.GetType().Equals(obj.GetType()))
            {
                return false;
            }
            var other = (SshCredentialCreate)obj;
            return (
                 this.Description == other.Description
                && this.Metadata == other.Metadata
                && this.Acl == other.Acl
                && this.PublicKey == other.PublicKey
                && this.OwnerId == other.OwnerId
            );
        }

    }
}
