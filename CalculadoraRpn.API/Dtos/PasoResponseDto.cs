using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRpn.API.Dtos;

public class PasoResponseDto
{
    public int Orden { get; set; }
    public string Token { get; set; } = string.Empty;
    public string EstadoPila { get; set; } = string.Empty;
}