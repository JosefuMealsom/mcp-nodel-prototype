using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace McpPrototype.Tools;

[McpServerToolType]
public static class NodelTools
{
    [McpServerTool, Description("Get a list of nodes")]
    public static async Task<string> GetNodes(
        HttpClient client)
    {
        HttpResponseMessage response = await client.GetAsync($"/REST/nodes");

        return await response.Content.ReadAsStringAsync();
    }

}
