/* Code generated for API Clients. DO NOT EDIT. */


using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace NgrokApi
{

    public class AgentIngresses
    {
        private IApiHttpClient apiClient;

        internal AgentIngresses(IApiHttpClient apiClient)
        {
            this.apiClient = apiClient;
        }

        // <summary>
        // Create a new Agent Ingress. The ngrok agent can be configured to connect to
        // ngrok via the new set of addresses on the returned Agent Ingress.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/agentingresses/create
        public async Task<AgentIngress> Create(AgentIngressCreate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            AgentIngressCreate body = arg;
            return await apiClient.Do<AgentIngress>(
                path: $"/agent_ingresses",
                method: new HttpMethod("post"),
                body: body,
                query: query
            );

        }

        // <summary>
        // Delete an Agent Ingress by ID
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/agentingresses/delete
        public async Task Delete(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            await apiClient.DoNoReturnBody<Empty>(
                path: $"/agent_ingresses/{arg.Id}",
                method: new HttpMethod("delete"),
                body: body,
                query: query
            );
        }

        // <summary>
        // Get the details of an Agent Ingress by ID.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/agentingresses/get
        public async Task<AgentIngress> Get(string id)
        {
            var arg = new Item() { Id = id };

            List<KeyValuePair<string, string>> query = null;
            Item body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            query = queryParams;
            return await apiClient.Do<AgentIngress>(
                path: $"/agent_ingresses/{arg.Id}",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }

        private async Task<AgentIngressList> ListPage(FilteredPaging arg)

        {
            List<KeyValuePair<string, string>> query = null;
            FilteredPaging body = null;
            var queryParams = new List<KeyValuePair<string, string>>();
            if (arg.BeforeId != null) queryParams.Add(new KeyValuePair<string, string>("before_id", arg.BeforeId));
            if (arg.Limit != null) queryParams.Add(new KeyValuePair<string, string>("limit", arg.Limit));
            if (arg.Filter != null) queryParams.Add(new KeyValuePair<string, string>("filter", arg.Filter));
            query = queryParams;
            return await apiClient.Do<AgentIngressList>(
                path: $"/agent_ingresses",
                method: new HttpMethod("get"),
                body: body,
                query: query
            );

        }
        // <summary>
        // List all Agent Ingresses owned by this account
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/agentingresses/list
        public IAsyncEnumerable<AgentIngress> List(string limit = null, string beforeId = null)
        {
            return new Iterator<AgentIngress>(beforeId, async lastId =>
            {
                var result = await this.ListPage(new FilteredPaging()
                {
                    BeforeId = lastId,
                    Limit = limit,
                });
                return result.Ingresses;
            });
        }

        // <summary>
        // Update attributes of an Agent Ingress by ID.
        // </summary>
        //
        // https://ngrok.com/docs/api-reference/agentingresses/update
        public async Task<AgentIngress> Update(AgentIngressUpdate arg)
        {
            List<KeyValuePair<string, string>> query = null;
            AgentIngressUpdate body = arg;
            return await apiClient.Do<AgentIngress>(
                path: $"/agent_ingresses/{arg.Id}",
                method: new HttpMethod("patch"),
                body: body,
                query: query
            );

        }
    }
}
