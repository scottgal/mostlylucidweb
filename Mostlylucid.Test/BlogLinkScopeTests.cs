using Mostlylucid.Middleware;
using Xunit;

namespace Mostlylucid.Test;

public class BlogLinkScopeTests
{
    [Fact]
    public void Shared_navigation_is_excluded_even_when_the_same_link_occurs_in_the_post()
    {
        const string link = "<a href=\"https://www.nuget.org/profiles/mostlylucid\">NuGet</a>";
        var main = $"<main id=\"contentcontainer\">{link}</main>";
        var page = $"<header>{link}</header>{main}<footer>{link}</footer>";
        var (start, end) = BrokenLinkArchiveMiddleware.ContentRange(page);
        Assert.Equal(main, page[start..end]);
    }

    [Fact]
    public void Htmx_post_is_processed_without_a_layout()
    {
        const string partial = "<div id=\"blogpost\"><a href=\"https://example.com\">Link</a></div>";
        Assert.Equal((0, partial.Length), BrokenLinkArchiveMiddleware.ContentRange(partial));
    }
}
