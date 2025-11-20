using System;
using System.Timers;
using MobileTrading.Models;

namespace MobileTrading.Services;

public class TradingEngineService
{
    public TradingState State { get; private set; } = new();
    public event Action? OnMarketTick;
    private readonly System.Timers.Timer _marketTimer;
    private readonly Random _random = new();

    public TradingEngineService()
    {
        // 🔥 CORRECCIÓN 1: Inicializar con 1 punto para que la gráfica no espere eternamente
        State.PriceHistory.Add(new PricePoint { Timestamp = DateTime.Now, Value = (double)State.CurrentPrice });

        _marketTimer = new System.Timers.Timer(1000);
        _marketTimer.Elapsed += MarketLoop;
    }

    public void ToggleBot()
    {
        State.IsRunning = !State.IsRunning;
        if (State.IsRunning) _marketTimer.Start();
        else _marketTimer.Stop();
        OnMarketTick?.Invoke();
    }

    private void MarketLoop(object? sender, ElapsedEventArgs e)
    {
        // 🔥 CORRECCIÓN 2: Blindaje total contra errores de hilo
        try
        {
            SimulateMarketMovement();

            if (State.IsRunning)
            {
                ExecuteStrategy();
            }

            CalculateMetrics();

            // Notificar a la UI (Si esto falla, no matará el servicio)
            OnMarketTick?.Invoke();
        }
        catch (Exception ex)
        {
            // Si ocurre un error, lo verás en la consola de Visual Studio (Output)
            System.Diagnostics.Debug.WriteLine($"🔴 CRITICAL ENGINE ERROR: {ex.Message}");
            System.Diagnostics.Debug.WriteLine(ex.StackTrace);
        }
    }

    private void SimulateMarketMovement()
    {
        State.PreviousPrice = State.CurrentPrice;
        decimal changePercent = (decimal)(_random.NextDouble() * 0.04 - 0.02);
        State.CurrentPrice += State.CurrentPrice * changePercent;

        State.PriceHistory.Add(new PricePoint { Timestamp = DateTime.Now, Value = (double)State.CurrentPrice });
        if (State.PriceHistory.Count > 50) State.PriceHistory.RemoveAt(0);
    }

    private void ExecuteStrategy()
    {
        // Estrategia simple de prueba
        if (State.DemoBalanceUSDT > 10 && State.CurrentPrice < State.PreviousPrice * 0.98m)
        {
            decimal amount = State.DemoBalanceUSDT * 0.5m;
            decimal pol = amount / State.CurrentPrice;
            State.DemoBalanceUSDT -= amount;
            State.DemoBalancePOL += pol;
            State.Operations.Add(new TradeOperation { Timestamp = DateTime.Now, Type = "BUY", Price = State.CurrentPrice, Amount = pol });
        }
        else if (State.DemoBalancePOL > 0 && State.CurrentPrice > State.PreviousPrice * 1.02m)
        {
            decimal usdt = State.DemoBalancePOL * State.CurrentPrice;
            // Calcular PnL simplificado buscando la última compra
            decimal buyPrice = State.Operations.LastOrDefault(o => o.Type == "BUY")?.Price ?? State.CurrentPrice;
            decimal pnl = usdt - (State.DemoBalancePOL * buyPrice);

            State.DemoBalancePOL = 0;
            State.DemoBalanceUSDT += usdt;
            State.ProfitLoss += pnl;

            State.Operations.Add(new TradeOperation { Timestamp = DateTime.Now, Type = "SELL", Price = State.CurrentPrice, Amount = 0, PnL_At_Close = pnl });
        }
    }

    private void CalculateMetrics()
    {
        decimal polValue = State.DemoBalancePOL * State.CurrentPrice;
        State.UnrealizedPnL = (State.DemoBalanceUSDT + polValue) - 1000m;
    }
}