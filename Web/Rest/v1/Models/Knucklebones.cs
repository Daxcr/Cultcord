using System.Text.Json;
using CotLMinigames.Knucklebones;
using Rose.Net;

namespace CotLMinigames.Web.Rest.v1.Models;

public static class KnucklebonesAI
{
    public static async Task GetResponse(Client client)
    {
        List<string> columns = [
            "left",
            "middle",
            "right"
        ];
        try
        {
            if (client.Body == null)
            {
                await client.Respond400();
                return;
            }

            Format format;
            try
            {
                format = JsonSerializer.Deserialize<Format>(client.Body!)!;
            }
            catch
            {
                await client.Respond400("Doesn't match format. Use <a href=\"https://github.com/Daxcr/Knucklebones.NET\">Cultcord's README</a> as a guide.");
                return;
            }

            byte column = (byte)KBPolicy.ChooseColumn(format.BotTable, format.PlayerTable, format.Dice)!;
            await client.Respond200(columns[column]);
        }
        catch
        {
            await client.Respond500();
        }
    }

    private class Format
    {
        public KBGameMetadata.Table BotTable { get; set; }
        public KBGameMetadata.Table PlayerTable { get; set; }
        public byte Dice { get; set; }
    }
}
