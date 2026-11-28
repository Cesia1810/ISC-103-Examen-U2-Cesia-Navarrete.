using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.Globalization;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services;

public class RpnService : IRpnService
{
    private readonly IReadOnlyDictionary<string, IOperador> _operadoresPorSimbolo;
    private readonly IReadOnlyList<IOperador> _operadores;

    public RpnService(IEnumerable<IOperador> operadores)
    {
        _operadores = operadores.ToList();
        _operadoresPorSimbolo = _operadores.ToDictionary(op => op.Simbolo);
    }

    public IReadOnlyList<IOperador> ObtenerOperadoresSoportados()
    {
        return _operadores;
    }

    public RpnEvaluacionResultado Evaluar(string expresion)
    {
        var respuesta = new RpnEvaluacionResultado();

        if (string.IsNullOrWhiteSpace(expresion))
        {
            respuesta.EsValida = false;
            respuesta.Error = "Error: la expresión no puede estar vacía.";
            return respuesta;
        }

        string[] tokens = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            respuesta.EsValida = false;
            respuesta.Error = "Error: la expresión no puede estar vacía.";
            return respuesta;
        }

        var pila = new Stack<decimal>();
        int orden = 1;

        foreach (string token in tokens)
        {
            if (decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal numero))
            {
                pila.Push(numero);
                respuesta.Pasos.Add(new RpnPasoResultado
                {
                    Orden = orden++,
                    Token = token,
                    EstadoPila = FormatearPila(pila)
                });
                continue;
            }

            if (!_operadoresPorSimbolo.TryGetValue(token, out IOperador? operador))
            {
                respuesta.EsValida = false;
                respuesta.Error = "Error por token desconocido";
                return respuesta;
            }

            if (pila.Count < 2)
            {
                respuesta.EsValida = false;
                respuesta.Error = "Error por operandos insuficientes";
                return respuesta;
            }

            decimal operandoDerecho = pila.Pop();
            decimal operandoIzquierdo = pila.Pop();

            try
            {
                decimal resultadoParcial = operador.Calcular(operandoIzquierdo, operandoDerecho);
                pila.Push(resultadoParcial);

                respuesta.Pasos.Add(new RpnPasoResultado
                {
                    Orden = orden++,
                    Token = token,
                    EstadoPila = FormatearPila(pila)
                });
            }
            catch (DivideByZeroException)
            {
                respuesta.EsValida = false;
                respuesta.Error = "Error por división entre cero";
                return respuesta;
            }
            catch (Exception ex)
            {
                respuesta.EsValida = false;
                respuesta.Error = ex.Message;
                return respuesta;
            }
        }

        if (pila.Count != 1)
        {
            respuesta.EsValida = false;
            respuesta.Error = "Error por valores sobrantes en la pila";
            return respuesta;
        }

        respuesta.EsValida = true;
        respuesta.Resultado = pila.Pop();
        return respuesta;
    }

    private static string FormatearPila(Stack<decimal> pila)
    {
        var elementos = pila.Reverse()
            .Select(n => n.ToString(CultureInfo.InvariantCulture));
        return string.Join(" ", elementos);
    }
}