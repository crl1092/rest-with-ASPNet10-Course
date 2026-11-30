using _03_First_EndPoint_Rest.Models;
using Microsoft.AspNetCore.Mvc;

namespace _03_First_EndPoint_Rest.Controllers;

[ApiController]
[Route("[controller]")]
public class GreetingController : ControllerBase
{
    private static long _counter = 0;
    private static readonly string _template = "Hello, {0}!";

    [HttpGet]
    public Greeting Get([FromQuery] string name = "World")
    {
        var id = Interlocked.Increment(ref _counter);
        var content = string.Format(_template, name);
        return new Greeting(1, content);
    }
}