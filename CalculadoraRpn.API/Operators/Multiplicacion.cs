using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public class Multiplicacion : OperadorBase
{
    public Multiplicacion() : base("*", "Multiplicación")
    {
    }

    public override string Descripcion => "Multiplica dos números: izquierda * derecha";

    public override decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo * operandoDerecho;
    }
}