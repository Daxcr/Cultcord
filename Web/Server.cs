using Rose.Net;
using CotLMinigames.Web.Rest.v1.Models;
using Rose.Net.Middleware.RateLimiting;

namespace CotLMinigames.Web;

public class Server : GenericServer
{
    public Server()
    {
        OnClientConnect += ClientConnect;
        OnClientRequest += ClientRequest;
        OnClientClose += ClientClose;

        AddRoute(Route.Get("/rest/v1/models/knucklebones", KnucklebonesAI.GetResponse));
        // AddMiddleware<FixedWindow>("/rest/v1/models/knucklebones"); // Add this once Rose.NET properly supports it
    }

    public async Task ClientConnect(Client client) { }

    public async Task ClientRequest(Client client)
    {
        await ApplyRoutes(client);
        if (client.RouteMatched)
            return;

        await client.RespondStatic();
    }

    public async Task ClientClose(Client client) { }
}
