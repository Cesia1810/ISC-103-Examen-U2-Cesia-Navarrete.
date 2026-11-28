using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Services;

public class RpnPasoResultado
{
    public int Orden { get; set; }
    public string Token { get; set; } = string.Empty;
    public string EstadoPila { get; set; } = string.Empty;
}

public class RpnEvaluacionResultado
{
    public bool EsValida { get; set; }
    public decimal? Resultado { get; set; }
    public string? Error { get; set; }
    public List<RpnPasoResultado> Pasos { get; set; } = new();
}