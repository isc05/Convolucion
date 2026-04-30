namespace Convolucion.Models;

/// <summary>
/// Representa el resultado completo de la simulación y la prueba estadística.
/// </summary>
public class SimulationResult
{
    public required List<double> GeneratedData { get; set; }
    public double DMax { get; set; }
    public double CriticalValue { get; set; }
    public bool IsValid { get; set; }
    public required string ConclusionMessage { get; set; }
}