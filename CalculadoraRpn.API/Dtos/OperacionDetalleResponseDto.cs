using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRpn.API.Dtos;

public class OperacionDetalleResponseDto : OperacionResponseDto
{
    public List<PasoResponseDto> Pasos { get; set; } = new();
}
