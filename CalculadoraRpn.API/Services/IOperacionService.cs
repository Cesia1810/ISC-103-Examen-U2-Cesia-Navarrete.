using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculadoraRpn.API.Entities;

namespace CalculadoraRpn.API.Services;

public interface IOperacionService
{
    Task<OperacionEntity> EvaluarYGuardarAsync(string expresion);
    Task<List<OperacionEntity>> ObtenerHistorialAsync();
    Task<OperacionEntity?> ObtenerPorIdConPasosAsync(Guid id);
    Task<bool> EliminarAsync(Guid id);
}