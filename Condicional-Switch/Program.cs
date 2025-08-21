

using System.Threading.Channels;
using System.Timers;

Console.WriteLine("Ingresa una de las siguientes opciones");
Console.WriteLine("1. Suma ");
Console.WriteLine("1. Resta ");
Console.WriteLine("1. Multiplicación ");

int opcion = int.Parse(Console.ReadLine());

switch (opcion)
{
	case 1:

        Console.WriteLine("Has elegido sumar :D");
        Console.WriteLine("Ingresa el primer número");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa el segundo número");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa el primer número");
        int num3 = int.Parse(Console.ReadLine());

        int resultado = num1 + num2+ num3;

        Console.WriteLine("El resultado es "+resultado);

        break;

    case 2:

        break;

    case 3:

   
        break;



    default:
        Console.WriteLine("Favor de ingresar una las opciones 1-3");
        break;
}

