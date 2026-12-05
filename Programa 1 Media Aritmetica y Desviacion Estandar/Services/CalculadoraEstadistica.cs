using Programa_1_Media_Aritmetica_y_Desviacion_Estandar.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hallar_la_Media_aritmetica_y_Desviacion_estandar.Services
{
    public class CalculadoraEstadistica
    {
        public double CalcularMedia(List<MuestraDatos> datos)
        {
            if (datos == null || datos.Count == 0) return 0;
            return datos.Average(d => d.Valor);
        }

        public double CalcularDesviacionEstandar(List<MuestraDatos> datos, double media)
        {
            if (datos == null || datos.Count <= 1) return 0;

            int n = datos.Count;
            double sumaCuadrados = datos.Sum(d => Math.Pow(d.Valor - media, 2));

            // División entre n - 1 (Desviación estándar muestral)
            return Math.Sqrt(sumaCuadrados / (n - 1));
        }
    }
}
