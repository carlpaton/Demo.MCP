using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Demo.MCP;

[McpServerToolType]
public partial class CarlBlogSearchTool(HttpClient client)
{
    [McpServerTool, Description("Search Carl Paton Blog for the given keyword using search.xml")]
    public async Task<List<BlogSearchResult>> SearchCarlPatonBlog(string keyword)
    {
        var url = "https://carlpaton.github.io/search.xml";
        Console.WriteLine($"[MCP] Fetching XML from: {url}");
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var xml = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"[MCP] Received XML, length: {xml.Length}");

        var results = new List<BlogSearchResult>();
        try
        {
            var doc = new System.Xml.XmlDocument();
            doc.LoadXml(xml);
            var entryNodes = doc.GetElementsByTagName("entry");
            foreach (System.Xml.XmlNode entry in entryNodes)
            {
                var titleNode = entry["title"];
                var linkNode = entry["link"];
                string? linkUrl = null;
                if (linkNode != null)
                {
                    var hrefAttr = linkNode.Attributes?["href"];
                    linkUrl = hrefAttr != null ? hrefAttr.Value : linkNode.InnerText;
                }
                if (titleNode != null && linkUrl != null &&
                    titleNode.InnerText.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(new BlogSearchResult
                    {
                        Title = titleNode.InnerText,
                        Url = $"https://carlpaton.github.io{linkUrl}"
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[MCP] Error parsing XML: {ex.Message}");
            return [];
        }

        return results;
    }
}