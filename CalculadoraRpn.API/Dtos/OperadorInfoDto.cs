using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRpn.API.Dtos;

public class OperadorInfoDto
{
    public string Simbolo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}