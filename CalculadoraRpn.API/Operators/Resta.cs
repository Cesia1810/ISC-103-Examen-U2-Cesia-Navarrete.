using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public class Resta : OperadorBase
{
    public Resta() : base("-", "Resta")
    {
    }

    public override string Descripcion => "Resta el operando derecho al izquierdo: izquierda - derecha";

    public override decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo - operandoDerecho;
    }
}