using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Convolucion.Models;
using Convolucion.Services;
using System.Collections.ObjectModel;

namespace Convolucion.ViewModels;

// Se usa partial class para que el Source Generator de CommunityToolkit construya la implementación de INotifyPropertyChanged
public partial class MainViewModel : ObservableObject
{
    private readonly IStatisticsService _statisticsService;

    [ObservableProperty]
    private string _sampleSizeInput = "100"; // Valor por defecto

    [ObservableProperty]
    private double _significanceLevel = 0.05; // 95% de confianza por defecto

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private SimulationResult? _result;

    // ObservableCollection notifica a la UI automáticamente cuando se añaden o remueven elementos
    public ObservableCollection<double> GeneratedNumbers { get; } = new();

    // Inyección del servicio
    public MainViewModel(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    [RelayCommand]
    private async Task GenerateAndTestAsync()
    {
        // Validaciones preventivas para asegurar el ciclo de vida
        if (IsBusy) return;

        if (!int.TryParse(SampleSizeInput, out int n) || n <= 0)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", "Ingrese un tamaño de muestra válido (entero mayor a 0).", "OK");
            return;
        }

        IsBusy = true;
        GeneratedNumbers.Clear();
        Result = null;

        try
        {
            // Llamada al servicio que ejecuta la carga matemática pesada en un hilo secundario
            var simulationResult = await _statisticsService.RunSimulationAndTestAsync(n, SignificanceLevel);

            // Actualizamos la UI en el hilo principal
            Result = simulationResult;

            foreach (var number in simulationResult.GeneratedData)
            {
                GeneratedNumbers.Add(number);
            }
        }
        catch (Exception ex)
        {
            // Manejo global de excepciones para este flujo. Evita que la app se crashee.
            await Application.Current!.MainPage!.DisplayAlert("Error Crítico", $"Ocurrió un problema: {ex.Message}", "OK");
        }
        finally
        {
            // Restauramos el estado del botón en todos los escenarios (incluso fallos)
            IsBusy = false;
        }
    }
}