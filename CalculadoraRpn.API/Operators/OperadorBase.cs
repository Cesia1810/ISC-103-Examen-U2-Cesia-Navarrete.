using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalculadoraRpn.API.Operators;

public abstract class OperadorBase : IOperador
{
    protected OperadorBase(string simbolo, string nombre)
    {
        Simbolo = simbolo;
        Nombre = nombre;
    }

    public string Simbolo { get; }
    public string Nombre { get; }
    public virtual string Descripcion => $"Operación {Nombre} ({Simbolo})";

    public abstract decimal Calcular(decimal operandoIzquierdo, decimal operandoDerecho);
}