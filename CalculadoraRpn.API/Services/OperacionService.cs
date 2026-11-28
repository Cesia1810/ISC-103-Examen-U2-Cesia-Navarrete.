using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services;

public class OperacionService : IOperacionService
{
    private readonly CalculadoraDbContext _context;
    private readonly IRpnService _rpnService;

    public OperacionService(CalculadoraDbContext context, IRpnService rpnService)
    {
        _context = context;
        _rpnService = rpnService;
    }

    public async Task<OperacionEntity> EvaluarYGuardarAsync(string expresion)
    {
        RpnEvaluacionResultado evaluacion = _rpnService.Evaluar(expresion);

        var operacion = new OperacionEntity
        {
            Id = Guid.NewGuid(),
            FechaCreacion = DateTime.UtcNow,
            Expresion = expresion,
            Resultado = evaluacion.Resultado,
            EsValida = evaluacion.EsValida,
            MensajeError = evaluacion.Error,
            Pasos = evaluacion.Pasos.Select(p => new PasoEntity
            {
                Id = Guid.NewGuid(),
                FechaCreacion = DateTime.UtcNow,
                Orden = p.Orden,
                Token = p.Token,
                EstadoPila = p.EstadoPila
            }).ToList()
        };

        _context.Operaciones.Add(operacion);
        await _context.SaveChangesAsync();

        return operacion;
    }

    public async Task<List<OperacionEntity>> ObtenerHistorialAsync()
    {
        return await _context.Operaciones
            .OrderByDescending(o => o.FechaCreacion)
            .ToListAsync();
    }

    public async Task<OperacionEntity?> ObtenerPorIdConPasosAsync(Guid id)
    {
        return await _context.Operaciones
            .Include(o => o.Pasos.OrderBy(p => p.Orden))
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<bool> EliminarAsync(Guid id)
    {
        OperacionEntity? operacion = await _context.Operaciones.FindAsync(id);
        if (operacion is null)
        {
            return false;
        }

        _context.Operaciones.Remove(operacion);
        await _context.SaveChangesAsync();
        return true;
    }
}