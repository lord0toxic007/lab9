using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Laboratorio 9 - Procedimientos\n");

        Ejercicio1();
        Ejercicio2();
        Ejercicio3();
        Ejercicio4();
        Ejercicio5();
    }

    static void Ejercicio1()
    {
        Console.WriteLine("\nEjercicio 1");

        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        Saludar(nombre);
        MostrarCurso();
    }

    static void Saludar(string nombre)
    {
        Console.WriteLine("Hola, " + nombre);
    }

    static void MostrarCurso()
    {
        Console.WriteLine("Curso Programación — Laboratorio 9");
    }

    static void Ejercicio2()
    {
        Console.WriteLine("\nEjercicio 2");

        Console.Write("Lado del cuadrado: ");
        double lado = double.Parse(Console.ReadLine());
        AreaCuadrado(lado);

        Console.Write("Base del rectángulo: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Altura del rectángulo: ");
        double h = double.Parse(Console.ReadLine());
        AreaRectangulo(b, h);

        Console.Write("Base del triángulo: ");
        double bt = double.Parse(Console.ReadLine());
        Console.Write("Altura del triángulo: ");
        double ht = double.Parse(Console.ReadLine());
        AreaTriangulo(bt, ht);
    }

    static void AreaCuadrado(double lado)
    {
        Console.WriteLine("Área cuadrado = " + (lado * lado));
    }

    static void AreaRectangulo(double b, double h)
    {
        Console.WriteLine("Área rectángulo = " + (b * h));
    }

    static void AreaTriangulo(double b, double h)
    {
        Console.WriteLine("Área triángulo = " + (b * h / 2));
    }

    static void Ejercicio3()
    {
        Console.WriteLine("\nEjercicio 3");

        int op;

        do
        {
            Console.WriteLine("\n1. Cuadrado");
            Console.WriteLine("2. Triángulo");
            Console.WriteLine("3. Línea");
            Console.WriteLine("4. Salir");
            Console.Write("Opción: ");
            op = int.Parse(Console.ReadLine());

            if (op != 4)
            {
                Console.Write("Ingrese N: ");
                int n = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1: DibujarCuadrado(n); break;
                    case 2: DibujarTriangulo(n); break;
                    case 3: DibujarLinea(n); break;
                }
            }

        } while (op != 4);
    }

    static void DibujarCuadrado(int n)
    {
        for (int i = 0; i < n; i++)
            Console.WriteLine(new string('*', n));
    }

    static void DibujarTriangulo(int n)
    {
        for (int i = 1; i <= n; i++)
            Console.WriteLine(new string('*', i));
    }

    static void DibujarLinea(int n)
    {
        Console.WriteLine(new string('*', n));
    }

    static void Ejercicio4()
    {
        Console.WriteLine("\nEjercicio 4");

        int aprobados = 0, reprobados = 0;
        double suma = 0;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write("Nota " + i + ": ");
            int nota = int.Parse(Console.ReadLine());

            EvaluarNota(nota, ref aprobados, ref reprobados);
            suma += nota;
        }

        MostrarResumen(suma, aprobados, reprobados);
    }

    static void EvaluarNota(int nota, ref int aprobados, ref int reprobados)
    {
        if (nota >= 61)
        {
            Console.WriteLine("Aprueba");
            aprobados++;
        }
        else
        {
            Console.WriteLine("Reprueba");
            reprobados++;
        }
    }

    static void MostrarResumen(double suma, int aprobados, int reprobados)
    {
        Console.WriteLine("Promedio: " + (suma / 5));
        Console.WriteLine("Aprobados: " + aprobados);
        Console.WriteLine("Reprobados: " + reprobados);
    }

    static void Ejercicio5()
    {
        Console.WriteLine("\nEjercicio 5");

        Console.Write("Número 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Número 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Antes: " + a + ", " + b);

        Intercambiar(ref a, ref b);

        Console.WriteLine("Después: " + a + ", " + b);
    }

    static void Intercambiar(ref int x, ref int y)
    {
        int temp = x;
        x = y;
        y = temp;
    }
}