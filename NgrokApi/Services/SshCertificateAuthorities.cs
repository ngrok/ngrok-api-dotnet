/* Code generated for API Clients. DO NOT EDIT. */


using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace NgrokApi
{

    // <summary>
    // An SSH Certificate Authority is a pair of an SSH Certificate and its private
    //  key that can be used to sign other SSH host and user certificates.
    // </summary>

    public class SshCertificateAuthorities
    {
        private IApiHttpClient apiClient;

        internal SshCertificateAuthorities(IApiHttpClient apiClient)
        {
            this.apiClient = apiClient;
        }

        // <summary>
        // Create a new SSH Certificate Authority
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/sshcertificateauthorities/create
        public async Task<SshCertificateAuthority> Create(SshCertificateAuthorityCreate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            SshCertificateAuthorityCreate body = arg;
            return await apiClient.Do<SshCertificateAuthority>(
                path: $"/ssh_certificate_authorities",
                method: new HttpMethod("post"),
                body: body,
                query: query
            );

        }

        // <summary>
        // Delete an SSH Certificate Authority
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/sshcertificateauthorities/delete
        public async Task Delete(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/ssh_certificate_authorities/{arg.Id}",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Get detailed information about an SSH Certificate Authority
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/sshcertificateauthorities/get
        public async Task<SshCertificateAuthority> Get(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            return await apiClient.Do<SshCertificateAuthority>(
                path: $"/ssh_certificate_authorities/{arg.Id}",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }

        private async Task<SshCertificateAuthorityList> ListPage(FilteredPaging arg)

        {
            List<KeyValuePair<string, string>> query = null;
            FilteredPaging body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            if (arg.BeforeId != null) queryParams.Add(new KeyValuePair<string, string>("before_id", arg.BeforeId));
            if (arg.Limit != null) queryParams.Add(new KeyValuePair<string, string>("limit", arg.Limit));
            if (arg.Filter != null) queryParams.Add(new KeyValuePair<string, string>("filter", arg.Filter));
            query = queryParams;
            return await apiClient.Do<SshCertificateAuthorityList>(
                path: $"/ssh_certificate_authorities",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }
        // <summary>
        // List all SSH Certificate Authorities on this account
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/sshcertificateauthorities/list
        public IAsyncEnumerable<SshCertificateAuthority> List(string limit = null, string beforeId = null)
        {
            return new Iterator<SshCertificateAuthority>(beforeId, async lastId =>
            {
                var result = await this.ListPage(new FilteredPaging()
                {
                    BeforeId = lastId,
                    Limit = limit,
                });
                return result.SshCertificateAuthorities;
            });
        }

        // <summary>
        // Update an SSH Certificate Authority
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/sshcertificateauthorities/update
        public async Task<SshCertificateAuthority> Update(SshCertificateAuthorityUpdate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            SshCertificateAuthorityUpdate body = arg;
            return await apiClient.Do<SshCertificateAuthority>(
                path: $"/ssh_certificate_authorities/{arg.Id}",
                method: new HttpMethod("patch"),
                body: body,
                query: query
            );

        }
    }
}
