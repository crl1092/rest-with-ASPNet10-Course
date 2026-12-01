using _03_First_EndPoint_Rest.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _03_First_EndPoint_Rest.Controllers;

[ApiController]
[Route("[controller]")]
public class CalculatorController : ControllerBase
{
   private readonly IMathService _mathService;
   public CalculatorController(IMathService mathService)
   {
      _mathService = mathService;
   }
   [HttpGet("sum/{firstNumber}/{secondNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetSum(string firstNumber, string secondNumber)
   {
     return _mathService.Sum(firstNumber, secondNumber);
   }
   
   
   [HttpGet("substract/{firstNumber}/{secondNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetSubtraction(string firstNumber, string secondNumber)
   {
      return _mathService.Subtract(firstNumber, secondNumber);
   }
   
   [HttpGet("multiply/{firstNumber}/{secondNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetMultiplication(string firstNumber, string secondNumber)
   {
      return _mathService.Multiply(firstNumber, secondNumber);
   }
   
   
   [HttpGet("division/{firstNumber}/{secondNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetDivision(string firstNumber, string secondNumber)
   {
      return _mathService.Divide(firstNumber, secondNumber);
   }
   
   [HttpGet("media/{firstNumber}/{secondNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetMedia(string firstNumber, string secondNumber)
   {
      return _mathService.Meal(firstNumber, secondNumber);
   }
   
   [HttpGet("raiz/{firstNumber}")]
   public Results<Ok<string>,BadRequest<string>> GetRaiz(String firstNumber)
   {
      return _mathService.SquareRoot(firstNumber);
   }

}