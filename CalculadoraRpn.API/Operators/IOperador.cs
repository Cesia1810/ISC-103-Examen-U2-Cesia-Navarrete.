using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public interface IOperador
{
    string Simbolo { get; }
    string Nombre { get; }
    string Descripcion { get; }
    decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho);
}