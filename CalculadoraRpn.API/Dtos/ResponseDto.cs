using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace CalculadoraRpn.API.Dtos;

public class ResponseDto<T>
{
    public bool Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}