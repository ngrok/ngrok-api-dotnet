/* Code generated for API Clients. DO NOT EDIT. */


using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace NgrokApi
{

    // <summary>
    // Reserved Domains are hostnames that you can listen for traffic on. Domains
    //  can be used to listen for http, https, or tls traffic. You may use a domain
    //  that you own by creating a CNAME record specified in the returned resource.
    //  This CNAME record points traffic for that domain to ngrok's edge servers.
    // </summary>

    public class ReservedDomains
    {
        private IApiHttpClient apiClient;

        internal ReservedDomains(IApiHttpClient apiClient)
        {
            this.apiClient = apiClient;
        }

        // <summary>
        // Create a new reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/create
        public async Task<ReservedDomain> Create(ReservedDomainCreate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            ReservedDomainCreate body = arg;
            return await apiClient.Do<ReservedDomain>(
                path: $"/reserved_domains",
                method: new HttpMethod("post"),
                body: body,
                query: query
            );

        }

        // <summary>
        // Delete a reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/delete
        public async Task Delete(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/reserved_domains/{arg.Id}",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Get the details of a reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/get
        public async Task<ReservedDomain> Get(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            return await apiClient.Do<ReservedDomain>(
                path: $"/reserved_domains/{arg.Id}",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }

        private async Task<ReservedDomainList> ListPage(FilteredPaging arg)

        {
            List<KeyValuePair<string, string>> query = null;
            FilteredPaging body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            if (arg.BeforeId != null) queryParams.Add(new KeyValuePair<string, string>("before_id", arg.BeforeId));
            if (arg.Limit != null) queryParams.Add(new KeyValuePair<string, string>("limit", arg.Limit));
            if (arg.Filter != null) queryParams.Add(new KeyValuePair<string, string>("filter", arg.Filter));
            query = queryParams;
            return await apiClient.Do<ReservedDomainList>(
                path: $"/reserved_domains",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }
        // <summary>
        // List all reserved domains on this account.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/list
        public IAsyncEnumerable<ReservedDomain> List(string limit = null, string beforeId = null)
        {
            return new Iterator<ReservedDomain>(beforeId, async lastId =>
            {
                var result = await this.ListPage(new FilteredPaging()
                {
                    BeforeId = lastId,
                    Limit = limit,
                });
                return result.ReservedDomains;
            });
        }

        // <summary>
        // Update the attributes of a reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/update
        public async Task<ReservedDomain> Update(ReservedDomainUpdate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            ReservedDomainUpdate body = arg;
            return await apiClient.Do<ReservedDomain>(
                path: $"/reserved_domains/{arg.Id}",
                method: new HttpMethod("patch"),
                body: body,
                query: query
            );

        }

        // <summary>
        // Detach the certificate management policy attached to a reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/delete-certificate-management-policy
        public async Task DeleteCertificateManagementPolicy(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/reserved_domains/{arg.Id}/certificate_management_policy",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Detach the certificate attached to a reserved domain.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/reserveddomains/delete-certificate
        public async Task DeleteCertificate(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/reserved_domains/{arg.Id}/certificate",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }
    }
}
