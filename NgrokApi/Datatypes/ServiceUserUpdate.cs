/* Code generated for API Clients. DO NOT EDIT. */


using System;
using System.Runtime;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace NgrokApi
{
    public class ServiceUserUpdate : HasId
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        // <summary>
        // human-readable name used to identify the service
        // </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        // <summary>
        // whether or not the service is active
        // </summary>
        [JsonProperty("active")]
        public bool? Active { get; set; }
        // <summary>
        // roles that replace the service user's current roles. Any choice other than
        // developer needs a plan with role-based access control.
        // </summary>
        [JsonProperty("roles")]
        public List<string> Roles { get; set; }

        public override string ToString()
        {
            return $"ServiceUserUpdate Id={ Id }  Name={ Name }  Active={ Active }  Roles={ Roles } ";
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Id?.GetHashCode() ?? 0);

                hash = hash * 23 + (Name?.GetHashCode() ?? 0);

                hash = hash * 23 + Convert.ToInt32(Active);
                hash = hash * 23 + (Roles?.GetHashCode() ?? 0);

                return hash;
            }
        }


        public override bool Equals(object obj)
        {
            if ((obj == null) || !this.GetType().Equals(obj.GetType()))
            {
                return false;
            }
            var other = (ServiceUserUpdate)obj;
            return (
                 this.Id == other.Id
                && this.Name == other.Name
                && this.Active == other.Active
                && this.Roles == other.Roles
            );
        }

    }
}
