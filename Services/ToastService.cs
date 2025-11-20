using System;
using System.Threading.Tasks;

namespace MobileTrading.Services;

public class ToastService
{
    public event Action<string, string>? OnShow;
    public event Action? OnHide;

    // Usamos async/await para evitar problemas de hilos con Timers viejos
    public async void ShowSuccess(string message) => await Show(message, "success");
    public async void ShowError(string message) => await Show(message, "error");
    public async void ShowInfo(string message) => await Show(message, "info");

    private async Task Show(string message, string type)
    {
        // 1. Mostrar
        OnShow?.Invoke(message, type);

        // 2. Esperar 3 segundos sin bloquear el hilo
        await Task.Delay(3000);

        // 3. Ocultar
        OnHide?.Invoke();
    }
}