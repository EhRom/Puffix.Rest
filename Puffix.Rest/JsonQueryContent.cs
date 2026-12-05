using System.Text.Json;

namespace Puffix.Rest;

public class JsonQueryContent(string queryContent) : StringQueryContent(queryContent), IQueryContent
{
    protected override string MimeType => "application/json";

    public static IQueryContent CreateNew(string queryContent)
    {
        return new JsonQueryContent(queryContent);
    }

    public static IQueryContent CreateNew<JsonContentT>(JsonContentT queryContent)
    {
        string jsonQueryContent = JsonSerializer.Serialize(queryContent);
        return new JsonQueryContent(jsonQueryContent);
    }
}