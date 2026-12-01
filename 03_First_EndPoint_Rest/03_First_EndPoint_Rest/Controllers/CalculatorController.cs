using Microsoft.AspNetCore.Mvc;

namespace _03_First_EndPoint_Rest.Controllers;

[ApiController]
[Route("[controller]")]
public class CalculatorController : ControllerBase
{
   [HttpGet("sum/{firstNumber}/{secondNumber}")]
   public IActionResult GetSum(string firstNumber, string secondNumber)
   {
      if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
      {
         var sum = ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber);
         return Ok($"{firstNumber} + {secondNumber} = {sum}");
      }
      return BadRequest("invalid input");
   }
   
   
   [HttpGet("substract/{firstNumber}/{secondNumber}")]
   public IActionResult GetSubtraction(string firstNumber, string secondNumber)
   {
      if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
      {
         var subtraction = ConvertToDecimal(firstNumber) - ConvertToDecimal(secondNumber);
         return Ok($"{firstNumber} - {secondNumber} = {subtraction}");
      }
      return BadRequest("invalid input");
   }
   
   [HttpGet("multiply/{firstNumber}/{secondNumber}")]
   public IActionResult GetMultiplication(string firstNumber, string secondNumber)
   {
      if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
      {
         var multiplication = ConvertToDecimal(firstNumber) * ConvertToDecimal(secondNumber);
         return Ok($"{firstNumber} X {secondNumber} = {multiplication}");
      }
      return BadRequest("invalid input");
   }
   
   
   [HttpGet("division/{firstNumber}/{secondNumber}")]
   public IActionResult GetDivision(string firstNumber, string secondNumber)
   {
      if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
      {
         if (secondNumber == "0")
         {
            return BadRequest("Não é possível fazer divisão por zero");
         }
         var division = ConvertToDecimal(firstNumber) / ConvertToDecimal(secondNumber);
         return Ok($"{firstNumber} / {secondNumber} = {division}");
      }
      return BadRequest("invalid input");
   }
   
   [HttpGet("media/{firstNumber}/{secondNumber}")]
   public IActionResult GetMedia(string firstNumber, string secondNumber)
   {
      if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
      {
         var media = (ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber)) / 2;
         return Ok($"Media = {media}");
      }
      return BadRequest("invalid input");
   }
   
   [HttpGet("raiz/{firstNumber}")]
   public IActionResult GetRaiz(String firstNumber)
   {
      if (IsNumeric(firstNumber))
      {
         var raiz =Math.Sqrt((double)ConvertToDecimal(firstNumber));
         return Ok($"A raiz quadrada de {firstNumber} é: {raiz}");
      }
      return BadRequest("invalid input");
   }

   private static bool IsNumeric(string strNumber)
   {
      decimal decimalValue;
      bool isNumber = decimal.TryParse(
         strNumber,
         System.Globalization.NumberStyles.Any,
         System.Globalization.NumberFormatInfo.InvariantInfo,
         out decimalValue
         );
      return isNumber;
   }

   private static decimal ConvertToDecimal(string strNumber)
   {
      decimal decimalValue;
      if (decimal.TryParse(
             strNumber,
             System.Globalization.NumberStyles.Any,
             System.Globalization.NumberFormatInfo.InvariantInfo,
             out decimalValue
             )
          )
      {
         return decimalValue;
      }

      return 0;
   }
}