namespace Demo.MCP.Tests;

public class CarlBlogSearchToolIntegrationTests
{
    [Fact]
    public async Task SearchCarlPatonBlog_RealRequest_ReturnsResults()
    {
        // Arrange
        var keyword = "C#";
        using var httpClient = new HttpClient();
        var tool = new CarlBlogSearchTool(httpClient);

        // Act
        var results = await tool.SearchCarlPatonBlog(keyword);

        // Assert
        Assert.NotNull(results);
        Assert.NotEmpty(results);
        Assert.All(results, r => Assert.False(string.IsNullOrWhiteSpace(r.Title)));
        Assert.All(results, r => Assert.False(string.IsNullOrWhiteSpace(r.Url)));
        Assert.Contains(results, r => r.Url.Contains("carlpaton.github.io", System.StringComparison.OrdinalIgnoreCase));
    }
}