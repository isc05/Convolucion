using Convolucion.Models;

namespace Convolucion.Services;

public interface IStatisticsService
{
    /// <summary>
    /// Genera variables aleatorias usando el método de convolución y evalúa su bondad de ajuste con K-S.
    /// </summary>
    /// <param name="sampleSize">Tamaño de la muestra a generar.</param>
    /// <param name="alpha">Nivel de significancia para la prueba K-S (ej. 0.05 para 95% de confianza).</param>
    /// <returns>Objeto SimulationResult con los datos y métricas generadas.</returns>
    Task<SimulationResult> RunSimulationAndTestAsync(int sampleSize, double alpha);
}