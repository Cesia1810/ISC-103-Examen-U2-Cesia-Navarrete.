using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public class Division : OperadorBase
{
    public Division() : base("/", "División")
    {
    }

    public override string Descripcion => "Divide el operando izquierdo entre el derecho (el divisor no puede ser cero)";

    public override decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        if (operandoDerecho == 0m)
        {
            throw new DivideByZeroException("Error por división entre cero.");
        }

        return operandoIzquierdo / operandoDerecho;
    }
}