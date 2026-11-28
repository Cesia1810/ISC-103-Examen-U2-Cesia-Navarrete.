using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos;

public class EvaluarExpresionRequestDto
{
    [Required(ErrorMessage = "La expresión RPN es obligatoria.")]
    [MaxLength(200, ErrorMessage = "La expresión no puede exceder los 200 caracteres.")]
    public string Expresion { get; set; } = string.Empty;
}