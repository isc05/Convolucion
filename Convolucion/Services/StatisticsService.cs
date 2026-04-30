using Convolucion.Models;
using MathNet.Numerics.Distributions;
using System;

namespace Convolucion.Services;

public class StatisticsService : IStatisticsService
{
    // Reutilizamos la instancia de Random para evitar agotar la entropía o generar las mismas semillas rápidamente
    private readonly Random _random = new();

    public async Task<SimulationResult> RunSimulationAndTestAsync(int sampleSize, double alpha)
    {
        // Ejecutamos en un hilo de fondo (Task.Run) para no bloquear la interfaz de usuario (UI Thread)
        // Esto previene "crasheos" por Application Not Responding (ANR).
        return await Task.Run(() =>
        {
            if (sampleSize <= 0)
                throw new ArgumentException("El tamaño de la muestra debe ser mayor a 0.");

            List<double> generatedData = GenerateNormalViaConvolution(sampleSize);

            return PerformKSTest(generatedData, alpha);
        });
    }

    private List<double> GenerateNormalViaConvolution(int n)
    {
        var data = new List<double>(n);

        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            // Generación de variable Normal Estándar mediante el teorema del límite central (Convolución de 12 uniformes)
            for (int j = 0; j < 12; j++)
            {
                sum += _random.NextDouble();
            }
            // Z ~ N(0,1)
            double z = sum - 6.0;
            // Redondeamos a 4 decimales para mayor legibilidad en UI
            data.Add(Math.Round(z, 4));
        }

        return data;
    }

    private SimulationResult PerformKSTest(List<double> data, double alpha)
    {
        // Ordenamos los datos de menor a mayor para calcular la Función de Distribución Empírica (ECDF)
        var sortedData = data.OrderBy(x => x).ToList();
        int n = sortedData.Count;
        double dMax = 0;

        // Distribución Normal Estándar teórica (Media = 0, Desviación = 1)
        var standardNormal = new Normal(0.0, 1.0);

        for (int i = 0; i < n; i++)
        {
            double x = sortedData[i];

            // F(x) Teórica (CDF)
            double cdfTheoretical = standardNormal.CumulativeDistribution(x);

            // F_n(x) Empíricas (extremo superior e inferior del escalón)
            double cdfEmpiricalUpper = (double)(i + 1) / n;
            double cdfEmpiricalLower = (double)i / n;

            // Diferencia máxima absoluta en este punto
            double d1 = Math.Abs(cdfEmpiricalUpper - cdfTheoretical);
            double d2 = Math.Abs(cdfEmpiricalLower - cdfTheoretical);

            dMax = Math.Max(dMax, Math.Max(d1, d2));
        }

        // Cálculo del valor crítico aproximado para la prueba K-S
        // Fórmula general para n > 35: C(alpha) / sqrt(n). 
        // Para alpha = 0.05, el coeficiente es ~1.36
        double coefficient = alpha switch
        {
            0.10 => 1.22,
            0.05 => 1.36,
            0.01 => 1.63,
            _ => 1.36 // Default 95% confianza
        };

        double criticalValue = coefficient / Math.Sqrt(n);

        // Criterio de aceptación: DMax debe ser menor o igual al valor crítico
        bool isValid = dMax <= criticalValue;

        string conclusion = isValid
            ? "Aprobado: Los datos siguen una distribución Normal Estándar."
            : "Rechazado: Los datos NO siguen una distribución Normal Estándar.";

        return new SimulationResult
        {
            GeneratedData = data, // Pasamos los datos originales (no los ordenados) a la UI
            DMax = Math.Round(dMax, 4),
            CriticalValue = Math.Round(criticalValue, 4),
            IsValid = isValid,
            ConclusionMessage = conclusion
        };
    }
}