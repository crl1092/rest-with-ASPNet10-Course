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