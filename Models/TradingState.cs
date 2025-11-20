using System;
using System.Collections.Generic;

namespace MobileTrading.Models
{
    public enum TradingStrategyType { Scalping, RSI_Divergence, MACD_Trend }

    public class TradingState
    {
        // Precios y Mercado
        public decimal CurrentPrice { get; set; } = 0.45m; // POL/USD
        public decimal PreviousPrice { get; set; } = 0.45m;

        // Balance
        public decimal DemoBalanceUSDT { get; set; } = 1000m;
        public decimal DemoBalancePOL { get; set; } = 0m;

        // Métricas de Rendimiento
        public decimal ProfitLoss { get; set; } = 0m;
        public decimal UnrealizedPnL { get; set; } = 0m; // Ganancia flotante

        // Estado del Bot
        public bool IsRunning { get; set; }
        public TradingStrategyType CurrentStrategy { get; set; } = TradingStrategyType.Scalping;

        // Historial para Gráficas
        public List<TradeOperation> Operations { get; set; } = []; // C# 14 collection literal
        public List<PricePoint> PriceHistory { get; set; } = [];
    }

    public class PricePoint
    {
        public DateTime Timestamp { get; set; }
        public double Value { get; set; } // LiveCharts prefiere double
    }

    public class TradeOperation
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } // "BUY" | "SELL"
        public decimal Price { get; set; }
        public decimal Amount { get; set; } // Cantidad de POL
        public decimal TotalUSDT { get; set; }
        public decimal PnL_At_Close { get; set; } // Solo para ventas
    }
}
