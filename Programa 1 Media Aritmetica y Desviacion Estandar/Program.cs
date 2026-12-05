using Hallar_la_Media_aritmetica_y_Desviacion_estandar.Services;
using Programa_1_Media_Aritmetica_y_Desviacion_Estandar.Services;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    
     {
        var lector = new LectorDatos();
    var calculadora = new CalculadoraEstadistica();
    List<Programa_1_Media_Aritmetica_y_Desviacion_Estandar.Models.MuestraDatos> datos = null;

        while (true)
         
     {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("    ANALIZADOR ESTADÍSTICO (PSP0)       ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Ingresar datos por Teclado");
            Console.WriteLine("2. Cargar datos desde un Archivo (.txt)");
            Console.WriteLine("3. Salir");
            Console.Write("\nSeleccione una opción: ");
            
            // Usamos .Trim() para evitar bloqueos por espacios o saltos de línea ocultos
            string opcion = Console.ReadLine()?.Trim();

            switch (opcion)
            {
                case "1":
                    datos = lector.LeerDesdeTeclado();
                    break;
                case "2":
                    Console.Write("\nIngrese la ruta del archivo de texto: ");
                    string ruta = Console.ReadLine();
    datos = lector.LeerDesdeArchivo(ruta);
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    Console.ReadKey();
                    continue;
            }

if (datos != null && datos.Count > 0)
{
    double media = calculadora.CalcularMedia(datos);
    double desviacion = calculadora.CalcularDesviacionEstandar(datos, media);

    Console.WriteLine($"\n========================================");
    Console.WriteLine($"            RESULTADOS                 ");
    Console.WriteLine($"========================================");
    Console.WriteLine($" Total de elementos (n): {datos.Count}");
    Console.WriteLine($" Media aritmética:       {media:F4}");
    Console.WriteLine($" Desviación estándar:    {desviacion:F4}");
    Console.WriteLine($"========================================");
}

            else
{
    Console.WriteLine("\n⚠️ No se cargaron datos o la lista está vacía.");
}

Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
Console.ReadKey();
        }
    }
}
