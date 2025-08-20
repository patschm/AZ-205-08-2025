using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DerdePoging;

public class MijnClass
{
    private readonly ILogger<MijnClass> _logger;

    public MijnClass(ILogger<MijnClass> logger)
    {
        _logger = logger;
    }

    [Function("FunctionTwee")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route ="blah/{nr:int}")] HttpRequest req,
        int nr = 42
        )
    {
        _logger.LogInformation($"C# HTTP trigger function processed a request. met nummer {nr}");
        return new OkObjectResult($"Welcome to Azure {nr} Functions!");
    }

    [Function("FunctionDrie")]
    public IActionResult Run3(
       // [TimerTrigger("0 */5 * * * *")] TimerInfo timerInfo
       [TimerTrigger("%data%")] TimerInfo timerInfo
        )
    {
        _logger.LogInformation($"C# HTTP trigger function processed a request. met nummer");
        return new OkObjectResult($"Welcome to Azure Functions!");
    }
}