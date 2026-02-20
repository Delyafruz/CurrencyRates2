using System.Net.Http;
using System.Globalization;
using System.Xml;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

try
{
    HttpClient client = new HttpClient();
    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

    string url = "https://www.nationalbank.kz/rss/get_rates.cfm?fdate=18.02.2026";
    string xmlResponse = await client.GetStringAsync(url);

    XmlDocument xmlDoc = new XmlDocument();
    xmlDoc.LoadXml(xmlResponse);
    string jsonText=JsonConvert.SerializeXmlNode(xmlDoc);
    JToken rootToken = JToken.Parse(jsonText);

    JToken itemToken = rootToken["rates"]["item"];

    Console.WriteLine("КУРСЫ ВАЛЮТ НАЦБАНКА РК (20.02.2026): ");
    decimal usdRate=0;
    int count = 0;
    foreach(JToken item in itemToken)
    {
        string code = item["title"]?.ToString() ?? "???";
        string rateStr = item["description"]?.ToString() ?? "0";
        string fullName = item["fullname"]?.ToString() ?? "Unknown";

        decimal rate = decimal.Parse(rateStr, CultureInfo.InvariantCulture);

        if (code== "USD")
        {
            usdRate = rate;
        }
        string formattedRate = rate.ToString("N2", CultureInfo.InvariantCulture).Replace(",", " ");
        Console.WriteLine($"{code,-5} - {formattedRate,12} KZT  ({fullName})");
        count++;
        
    }
    Console.WriteLine($"\nTotal currencies: {count}");
    Console.WriteLine(" \nBITCOIN RATE: ");

    string btcUrl = "https://api.coingecko.com/api/v3/simple/price?ids=bitcoin&vs_currencies=usd";
    string btcResponse = await client.GetStringAsync(btcUrl);

    JToken btcTiken = JToken.Parse(btcResponse);

    decimal btcInUsd=btcTiken["bitcoin"]["usd"].Value<decimal>();
    decimal btcInKzt = btcInUsd * usdRate;

    string btcUsdFormatted = btcInUsd.ToString("N2", CultureInfo.InvariantCulture).Replace(",", " ");
    string btcKztFormatted = btcInKzt.ToString("N0", CultureInfo.InvariantCulture).Replace(",", " ");

    Console.WriteLine($"BTC -> USD: {btcUsdFormatted} $");
    Console.WriteLine($"BTC -> KZT: {btcKztFormatted} KZT");

}
catch (HttpRequestException ex)
{
    Console.WriteLine("❌ Network error: Failed to retrieve data.");
}
catch
{
    Console.WriteLine("❌ An unexpected error occurred.");
}