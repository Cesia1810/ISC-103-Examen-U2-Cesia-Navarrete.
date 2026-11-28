using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services;

public interface IRpnService
{
    RpnEvaluacionResultado Evaluar(string expresion);
    IReadOnlyList<IOperador> ObtenerOperadoresSoportados();
}