using imc.Console.Models;

Console.WriteLine("Calculadora de índice de masa corporal");
Console.WriteLine();


decimal peso=ReadDecimal("propociones el peso:");
decimal estatura = ReadDecimal(" propocione la altura en metros:");

// realizar calculos 
 var imc = CalculadoraImc.IndicedeMasaCorporal(peso, estatura);
Console.WriteLine($"El indice de masa corporal es {imc:f4}");
var situacionNutricional = CalculadoraImc.SituacionNutricional(imc);
Console.WriteLine($"el estado nutricional de la persona es:{situacionNutricional}");

 static decimal ReadDecimal(string indicacion)
{
    bool valorEsValido = false;
    decimal valor;
    do
    {
        Console.Write($"{indicacion}");
        var entrada = Console.ReadLine();
        valorEsValido = decimal.TryParse( entrada, out valor);
       
        if (!valorEsValido)
        {
            Console.WriteLine("el dato propocionado debe ser numerico.");
        }
    } while (!valorEsValido);
    return valor;
}
 