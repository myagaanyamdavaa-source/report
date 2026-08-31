using System.Reflection;
using System.Text;

namespace TransportSystemMVP.Helpers;

public static class ExportHelper
{
    public static byte[] ToCsv<T>(IEnumerable<T> items)
    {
        var list = items.ToList();
        if (!list.Any())
        {
            return Encoding.UTF8.GetBytes("No data\r\n");
        }

        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead)
            .ToArray();

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", props.Select(p => EscapeCsv(p.Name))));

        foreach (var item in list)
        {
            var values = props.Select(p => EscapeCsv(p.GetValue(item)?.ToString() ?? string.Empty));
            sb.AppendLine(string.Join(",", values));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
