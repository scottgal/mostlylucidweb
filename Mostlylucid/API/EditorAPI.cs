using Microsoft.AspNetCore.Mvc;
using Mostlylucid.Services.Markdown;

namespace Mostlylucid.API;

[Route("api/editor")]
[ApiController]
public class Editor(MarkdownRenderingService markdownBlogService) : ControllerBase
{
    [HttpPost]
    [Route("getcontent")]
    public IActionResult GetContent([FromBody] ContentModel model)
    {
        var blogPost = markdownBlogService.GetPageFromMarkdown(model.Content, DateTime.Now, "");
        if (blogPost == null)
        {
            return BadRequest("Invalid markdown content - must start with a # heading");
        }
        return Ok(blogPost); // Use Ok() for proper JSON responses
    }

    public class ContentModel
    {
        public string Content { get; set; }
    }
}