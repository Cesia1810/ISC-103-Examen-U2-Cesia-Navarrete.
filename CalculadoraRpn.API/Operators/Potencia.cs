using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public class Potencia : OperadorBase
{
    public Potencia() : base("^", "Potencia")
    {
    }

    public override string Descripcion => "Eleva la base izquierda a la potencia derecha: izquierda ^ derecha";

    public override decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        double resultado = Math.Pow((double)operandoIzquierdo, (double)operandoDerecho);

        if (double.IsNaN(resultado) || double.IsInfinity(resultado))
        {
            throw new OverflowException("El resultado de la potencia está fuera del rango permitido.");
        }

        return Convert.ToDecimal(resultado);
    }
}