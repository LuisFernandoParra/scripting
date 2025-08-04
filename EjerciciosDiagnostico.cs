using System;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static bool EsPrimo(int num)
    {
        if (num < 2) return false;
        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0) return false;
        }
        return true;
    }


    static void FibonacciPrimos(int n)
    {
        int a = 0, b = 1;

        for (int i = 0; i < n; i++)
        {
            int fib = a;

            if (EsPrimo(fib))
            {
                Console.Write(fib + " ");
            }


            int temp = a + b;
            a = b;
            b = temp;
        }
    }

    static void numero()
    {
        Console.WriteLine("\nescribe la cantidad de segundos que desea: ");
        int s = int.Parse(Console.ReadLine());
        double h = s / 3600;
        int horas = (int)Math.Floor(h);
        if (s % 3600 >= 1)
        {
            int r = s % 3600;
            double m = r / 60;
            int minutos = (int)Math.Floor(m);
            if (r % 60 >= 1)
            {
                int r2 = r % 60;
                Console.WriteLine($"{horas}:{minutos}:{r2}");
            }
            else
            {
                Console.WriteLine($"{horas}:{minutos}:0");

            }
        }
        else
        {
                Console.WriteLine($"{horas}:0:0");
            
        }


    }

    static void chance()
    {
        Console.WriteLine("\nPorfavor digite el numero que desea: ");
        int nu = int.Parse(Console.ReadLine());
        string nuString = nu.ToString();
        char[] nuArray = nuString.ToCharArray();
       
        

        while (nu > 9999)
        {
            Console.WriteLine("\nPorfavor digite el numero que desea: ");
            nu = int.Parse(Console.ReadLine());

        }
        while (nu < 1000)
        {
            Console.WriteLine("\nPorfavor digite el numero que desea: ");
            nu = int.Parse(Console.ReadLine());

        }
        int ganador = nu;
        Console.WriteLine("\nCuanto esta dispuesto a apostar: ");
        int dinero = int.Parse(Console.ReadLine());
        string ganadorString = ganador.ToString();
        char[] ganadorArray = ganadorString.ToCharArray();
       

        if (ganador == nu)
        {
            int plata = dinero * 4500;
            Console.WriteLine(plata);
            return;
        }
        if (nuArray[3]== ganadorArray[3])
        {
            int plata = dinero * 5;
            Console.WriteLine(plata);
            return;
        }
        if (nuArray[3] == ganadorArray[3] && nuArray[2] == ganadorArray[2])
        {
            int plata = dinero * 50;
            Console.WriteLine(plata);
            return;
        }

        if (nuArray[3] == ganadorArray[3] && nuArray[2] == ganadorArray[2] && nuArray[1] == ganadorArray[1])
        {
            int plata = dinero * 400;
            Console.WriteLine(plata);
            return;
        }

        Array.Sort(nuArray);
        if (nuArray == ganadorArray)
        {
            int plata = dinero * 200;
            Console.WriteLine(plata);
            return;
        }

       

        else {
            Console.WriteLine("0");
        }
    }


    static void Main()
    {
        Console.Write("Ingrese el número de términos: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"Números primos en la serie de Fibonacci hasta el término {n}:");
        FibonacciPrimos(n);

        numero();
        chance();

        new MessageManager().Run();
        
    }
}

public abstract class AbstractSample
{
    private string message;

    public AbstractSample(string message) => this.message = message;

    public abstract void PrintMessage (string m);
    public virtual void InvertMessage (string m)
    {
        string invertido = new string(m.Reverse().ToArray());
    }

    protected string GetMessage() 
    {
        return message;
    }

    protected void SetMessage(string m)
    {
        message = m;
    }
}

public class Pogo : AbstractSample
{
    public Pogo(string message) : base(message)
    {
    }

    public override void PrintMessage(string m) { 
        SetMessage(m);
        Console.WriteLine(GetMessage());
    }
}

public class MessageManager
{
    public void Run()
    {
        AbstractSample normal = new Pogo("Hola Mundo");
        normal.PrintMessage("Hola Mundo");
    }
}
