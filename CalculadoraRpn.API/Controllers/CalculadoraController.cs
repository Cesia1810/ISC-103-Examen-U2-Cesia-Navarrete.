using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Mappers;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculadoraController : ControllerBase
{
    private readonly IOperacionService _operacionService;
    private readonly IEnumerable<IOperador> _operadores;

    public CalculadoraController(
        IOperacionService operacionService,
        IEnumerable<IOperador> operadores)
    {
        _operacionService = operacionService;
        _operadores = operadores;
    }

    [HttpPost("evaluar")]
    public async Task<ActionResult<ResponseDto<OperacionDetalleResponseDto>>> Evaluar(
        [FromBody] EvaluarExpresionRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Expresion))
        {
            return BadRequest(new ResponseDto<OperacionDetalleResponseDto>
            {
                Status = false,
                Message = "La expresión RPN no puede estar vacía.",
                Data = null
            });
        }

        var operacion = await _operacionService.EvaluarYGuardarAsync(request.Expresion);
        var dto = OperacionMapper.ToDetalleDto(operacion);

        if (!operacion.EsValida)
        {
            return BadRequest(new ResponseDto<OperacionDetalleResponseDto>
            {
                Status = false,
                Message = operacion.MensajeError ?? "La expresión RPN es inválida.",
                Data = dto
            });
        }

        return Ok(new ResponseDto<OperacionDetalleResponseDto>
        {
            Status = true,
            Message = "Expresión evaluada correctamente.",
            Data = dto
        });
    }

    [HttpGet("historial")]
    public async Task<ActionResult<ResponseDto<List<OperacionResponseDto>>>> ObtenerHistorial()
    {
        var operaciones = await _operacionService.ObtenerHistorialAsync();
        var listaDto = operaciones.Select(OperacionMapper.ToDto).ToList();

        return Ok(new ResponseDto<List<OperacionResponseDto>>
        {
            Status = true,
            Message = "Historial obtenido correctamente.",
            Data = listaDto
        });
    }

    [HttpGet("historial/{id:guid}")]
    public async Task<ActionResult<ResponseDto<OperacionDetalleResponseDto>>> ObtenerPorId(Guid id)
    {
        var operacion = await _operacionService.ObtenerPorIdConPasosAsync(id);
        if (operacion is null)
        {
            return NotFound(new ResponseDto<OperacionDetalleResponseDto>
            {
                Status = false,
                Message = $"No se encontró ninguna operación con el ID {id}.",
                Data = null
            });
        }

        return Ok(new ResponseDto<OperacionDetalleResponseDto>
        {
            Status = true,
            Message = "Detalle de la operación obtenido correctamente.",
            Data = OperacionMapper.ToDetalleDto(operacion)
        });
    }

    [HttpDelete("historial/{id:guid}")]
    public async Task<ActionResult<ResponseDto<object>>> Eliminar(Guid id)
    {
        var eliminado = await _operacionService.EliminarAsync(id);
        if (!eliminado)
        {
            return NotFound(new ResponseDto<object>
            {
                Status = false,
                Message = $"No se encontró ninguna operación con el ID {id}.",
                Data = null
            });
        }

        return Ok(new ResponseDto<object>
        {
            Status = true,
            Message = "Operación eliminada correctamente.",
            Data = null
        });
    }

    [HttpGet("operadores")]
    public ActionResult<ResponseDto<List<OperadorInfoDto>>> ObtenerOperadores()
    {
        var operadoresDto = _operadores
            .Select(OperacionMapper.ToOperadorDto)
            .ToList();

        return Ok(new ResponseDto<List<OperadorInfoDto>>
        {
            Status = true,
            Message = "Operadores soportados obtenidos correctamente.",
            Data = operadoresDto
        });
    }
}