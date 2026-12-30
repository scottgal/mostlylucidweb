using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Mostlylucid.Helpers;
using Mostlylucid.MarkdownTranslator.Models;

namespace Mostlylucid.API;

[ApiController]
[Route("api/translate")]
public class TranslateAPI(
    IBackgroundTranslateService backgroundTranslateService,
    TranslateCacheService translateCacheService) : ControllerBase
{
    [HttpPost("start-translation")]
   // [ValidateAntiForgeryToken]
    public async Task<Results<Ok<string>, BadRequest<string>>> StartTranslation([FromBody] MarkdownTranslationModel model)
    {
        if(ModelState.IsValid == false)
        {
            return TypedResults.BadRequest("Invalid model");
        }
        if(!backgroundTranslateService.TranslationServiceUp)
        {
            return TypedResults.BadRequest("Translation service is down");
        }
        // Create a unique identifier for this translation task
        var taskId = Guid.NewGuid().ToString("N");
        var userId = Request.GetUserId(Response);
        
        // Trigger translation and store the associated task
        var translationTask = await backgroundTranslateService.Translate(model);
    
        var translateTask = new TranslateTask(taskId, DateTime.Now,  model.Language, translationTask);
        translateCacheService.AddTask(userId, translateTask);

        // Return the task ID to the client
        return TypedResults.Ok(taskId);
    }
    

    [HttpGet("ping")]
    public async Task<Results<Ok<string>, BadRequest<string>>> Ping()
    {
        // Do a live ping to the translation service, not just check cached status
        var isUp = await backgroundTranslateService.Ping(HttpContext.RequestAborted);
        if (isUp)
            return TypedResults.Ok<string>("Good");
        return TypedResults.BadRequest("Translation service is not available");
    }

    [HttpGet("check-status/{taskId}")]
    public Results<Ok<TaskStatus>, NotFound<string>> CheckStatus(string taskId)
    {
        var userId = Request.GetUserId(Response);
        var tasks = translateCacheService.GetTasks(userId);
        var translationTask = tasks.FirstOrDefault(t => t.TaskId == taskId)?.Task;
        // Check if the task exists
        if (translationTask == null) return TypedResults.NotFound("Task not found");
        switch (translationTask.IsCompletedSuccessfully)
        {
            // Check the status of the task
            case true:
                return TypedResults.Ok(new TaskStatus("Completed"));
            case false when translationTask.IsFaulted:
                return TypedResults.Ok(new TaskStatus("Failed", translationTask.Exception?.Message));
            case false when translationTask.IsCanceled:
                return TypedResults.Ok(new TaskStatus("Canceled"));
            case false when !translationTask.IsCompleted:
                return TypedResults.Ok(new TaskStatus("In progress"));
            default: return TypedResults.NotFound("Task not found");
        }
    }
    
    [HttpGet]
    [Route("get-translation/{taskId}")]
    public async Task<Results<JsonHttpResult<TranslateResultTask>, BadRequest<string>>> GetTranslation(string taskId)
    {
        var userId = Request.GetUserId(Response);
        var tasks = translateCacheService.GetTasks(userId);
       
        var translationTask = tasks.FirstOrDefault(t => t.TaskId == taskId);
        if (translationTask == null) return TypedResults.BadRequest("Task not found");
        var result = new TranslateResultTask(translationTask, true);
        return TypedResults.Json(result);
    }
}

public record TaskStatus(string Status, string? Error = "");