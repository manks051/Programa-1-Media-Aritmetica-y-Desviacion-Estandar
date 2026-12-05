using System;
using System.Collections.Generic;
using System.Text;
using Programa_1_Media_Aritmetica_y_Desviacion_Estandar.Models;

namespace Programa_1_Media_Aritmetica_y_Desviacion_Estandar.Services
{
    public class LectorDatos
    {
        public List<MuestraDatos> LeerDesdeTeclado()
        {
            var lista = new List<MuestraDatos>();
            Console.WriteLine("\n--- INGRESO POR TECLADO ---");
            Console.WriteLine("Escribe un número real y presiona Enter. Escribe 'fin' para terminar:");

            while (true)
            {
                Console.Write("Valor: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Trim().ToLower() == "fin")
                {
                    break;
                }

                if (double.TryParse(input, out double valor))
                {
                    lista.Add(new MuestraDatos { Valor = valor });
                }
                else
                {
                    Console.WriteLine("❌ Valor no válido. Ingrese un número real o 'fin'.");
                }
            }

            return lista;
        }

        public List<MuestraDatos> LeerDesdeArchivo(string rutaArchivo)
        {
            var lista = new List<MuestraDatos>();
            try
            {
                if (File.Exists(rutaArchivo))
                {
                    string[] lineas = File.ReadAllLines(rutaArchivo);
                    foreach (var linea in lineas)
                    {
                        if (double.TryParse(linea.Trim(), out double valor))
                        {
                            lista.Add(new MuestraDatos { Valor = valor });
                        }
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ El archivo especificado no existe.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer el archivo: {ex.Message}");
            }

            return lista;
        }
    }
}
     
