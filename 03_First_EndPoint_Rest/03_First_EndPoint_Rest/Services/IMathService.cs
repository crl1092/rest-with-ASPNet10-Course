using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _03_First_EndPoint_Rest.Services;

public  interface IMathService
{
    public  Results<Ok<string>, BadRequest<string>> Sum(string firstNumber, string secondNumber);
    public Results<Ok<string>, BadRequest<string>> Subtract(string firstNumber, string secondNumber);
    public Results<Ok<string>, BadRequest<string>> Multiply(string firstNumber, string secondNumber);
    public Results<Ok<string>, BadRequest<string>> Divide(string firstNumber, string secondNumber);
    
    public Results<Ok<string>,BadRequest<string>> Meal(string firstNumber, string secondNumber);
    
    public Results<Ok<string>, BadRequest<string>> SquareRoot(string number);
}