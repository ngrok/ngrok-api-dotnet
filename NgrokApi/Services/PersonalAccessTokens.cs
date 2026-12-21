/* Code generated for API Clients. DO NOT EDIT. */


using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace NgrokApi
{

    // <summary>
    // Access tokens are scoped bearer credentials for the ngrok agent, the ngrok
    //  API, and the ngrok MCP server. A token acts as its owner, a user or a
    //  service user, and can use only its scopes, and only while the owner's
    //  current role still grants them. The token value is returned only when it
    //  is created; store it securely.
    // </summary>

    public class PersonalAccessTokens
    {
        private IApiHttpClient apiClient;

        internal PersonalAccessTokens(IApiHttpClient apiClient)
        {
            this.apiClient = apiClient;
        }

        // <summary>
        // Create a new access token. The token value is returned only in this response and
        // can't be retrieved later. If you lose it, create a new token.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/create
        public async Task<PersonalAccessToken> Create(PersonalAccessTokenCreate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            PersonalAccessTokenCreate body = arg;
            return await apiClient.Do<PersonalAccessToken>(
                path: $"/access_tokens",
                method: new HttpMethod("post"),
                body: body,
                query: query
            );

        }

        // <summary>
        // Delete an access token by ID. The token stops working within about two minutes
        // and disappears from Get/List, but is not permanently removed -- it may be
        // restored by an ngrok operator as part of a support request. Agents that
        // connected with the token disconnect when it stops working, and they cannot
        // reconnect with it.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/delete
        public async Task Delete(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/access_tokens/{arg.Id}",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Revoke an access token by ID. The token stops working within about two minutes.
        // Unlike Delete, a revoked token remains visible in Get/List responses. Agents
        // that connected with the token disconnect when it stops working, and they cannot
        // reconnect with it.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/revoke
        public async Task Revoke(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = arg;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/access_tokens/{arg.Id}/revoke",
                method: new HttpMethod("post"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Get an access token by ID.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/get
        public async Task<PersonalAccessToken> Get(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            return await apiClient.Do<PersonalAccessToken>(
                path: $"/access_tokens/{arg.Id}",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }

        private async Task<PersonalAccessTokenList> ListPage(FilteredPaging arg)

        {
            List<KeyValuePair<string, string>> query = null;
            FilteredPaging body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            if (arg.BeforeId != null) queryParams.Add(new KeyValuePair<string, string>("before_id", arg.BeforeId));
            if (arg.Limit != null) queryParams.Add(new KeyValuePair<string, string>("limit", arg.Limit));
            if (arg.Filter != null) queryParams.Add(new KeyValuePair<string, string>("filter", arg.Filter));
            query = queryParams;
            return await apiClient.Do<PersonalAccessTokenList>(
                path: $"/access_tokens",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }
        // <summary>
        // List all access tokens for this account
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/list
        public IAsyncEnumerable<PersonalAccessToken> List(string limit = null, string beforeId = null)
        {
            return new Iterator<PersonalAccessToken>(beforeId, async lastId =>
            {
                var result = await this.ListPage(new FilteredPaging()
                {
                    BeforeId = lastId,
                    Limit = limit,
                });
                return result.Tokens;
            });
        }

        // <summary>
        // Update the description, scopes, or acl of an access token by ID.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/personalaccesstokens/update
        public async Task<PersonalAccessToken> Update(PersonalAccessTokenUpdate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            PersonalAccessTokenUpdate body = arg;
            return await apiClient.Do<PersonalAccessToken>(
                path: $"/access_tokens/{arg.Id}",
                method: new HttpMethod("patch"),
                body: body,
                query: query
            );

        }
    }
}
