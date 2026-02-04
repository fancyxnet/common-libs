using System.Net;

namespace Cracker.Utils;

public static class HttpUtils
{
    public static string? GetBrowserByUA(string? userAgent)
    {
        var parser = UAParser.Parser.GetDefault().Parse(userAgent);
        return parser.String;
    }

    public static bool IsValidIP(string ipString)
    {
        return IPAddress.TryParse(ipString, out IPAddress? address) && address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
    }
}