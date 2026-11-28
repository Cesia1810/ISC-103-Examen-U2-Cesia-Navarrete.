using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRpn.API.Operators;

public class Suma : OperadorBase
{
    public Suma() : base("+", "Suma")
    {
    }

    public override string Descripcion => "Suma dos numeros: izquierda + derecha";

    public override decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo + operandoDerecho;
    }
}