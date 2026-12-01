using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _03_First_EndPoint_Rest.Services;

public class MathService : IMathService
{
    public Results<Ok<string>,BadRequest<string>> Sum(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            var sum = ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber);
            return TypedResults.Ok($"{firstNumber} + {secondNumber} = {sum}");
        }
        return TypedResults.BadRequest("invalid input");
    }

    public Results<Ok<string>, BadRequest<string>> Subtract(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            var subtraction = ConvertToDecimal(firstNumber) - ConvertToDecimal(secondNumber);
            return TypedResults.Ok($"{firstNumber} - {secondNumber} = {subtraction}");
        }
        return TypedResults.BadRequest("invalid input");
    }

    public Results<Ok<string>, BadRequest<string>> Multiply(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            var multiplication = ConvertToDecimal(firstNumber) * ConvertToDecimal(secondNumber);
            return TypedResults.Ok($"{firstNumber} * {secondNumber} = {multiplication}");
        }
        return TypedResults.BadRequest("invalid input");
    }

    public Results<Ok<string>, BadRequest<string>> Divide(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            if (ConvertToDecimal(secondNumber) == 0)
            {
                return TypedResults.BadRequest("Não é possível fazer divisões por zero!");
            }
            var division = ConvertToDecimal(firstNumber) / ConvertToDecimal(secondNumber);
            return TypedResults.Ok($"{firstNumber} / {secondNumber} = {division}");
        }
        return TypedResults.BadRequest("invalid input");
    }

    public Results<Ok<string>, BadRequest<string>> Meal(string firstNumber, string secondNumber)
    {
        if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
        {
            var meal = (ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber)) / 2;
            return TypedResults.Ok($"A media é: {meal}");
        }
        return TypedResults.BadRequest("invalid input");
    }

    public Results<Ok<string>, BadRequest<string>> SquareRoot(string number)
    {
        if (IsNumeric(number))
        {
            var  squareRoot = Math.Sqrt((double) ConvertToDecimal(number));
            return TypedResults.Ok($"A raiz quadrada de  {number} é: {squareRoot}");
        }
        return TypedResults.BadRequest("invalid input");
    }
    
    
    private bool IsNumeric(string strtNumber)
    {
        decimal valorConvertido ;
        return decimal.TryParse(strtNumber, System.Globalization.NumberStyles.Any,
            System.Globalization.NumberFormatInfo.InvariantInfo, out valorConvertido);
    }

    private decimal ConvertToDecimal(string strNumber)
    {
        decimal valorConvertido;
        if (decimal.TryParse(strNumber, System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo, out valorConvertido))
        {
            return valorConvertido;
        }
        return 0;
    }
}