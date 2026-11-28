using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Mappers;

public static class OperacionMapper
{
    public static OperacionResponseDto ToDto(OperacionEntity entity)
    {
        return new OperacionResponseDto
        {
            Id = entity.Id,
            Expresion = entity.Expresion,
            Resultado = entity.Resultado,
            EsValida = entity.EsValida,
            MensajeError = entity.MensajeError,
            FechaCreacion = entity.FechaCreacion
        };
    }

    public static OperacionDetalleResponseDto ToDetalleDto(OperacionEntity entity)
    {
        return new OperacionDetalleResponseDto
        {
            Id = entity.Id,
            Expresion = entity.Expresion,
            Resultado = entity.Resultado,
            EsValida = entity.EsValida,
            MensajeError = entity.MensajeError,
            FechaCreacion = entity.FechaCreacion,
            Pasos = entity.Pasos
                .OrderBy(p => p.Orden)
                .Select(p => new PasoResponseDto
                {
                    Orden = p.Orden,
                    Token = p.Token,
                    EstadoPila = p.EstadoPila
                })
                .ToList()
        };
    }

    public static OperadorInfoDto ToOperadorDto(IOperador operador)
    {
        return new OperadorInfoDto
        {
            Simbolo = operador.Simbolo,
            Nombre = operador.Nombre,
            Descripcion = operador.Descripcion
        };
    }
}