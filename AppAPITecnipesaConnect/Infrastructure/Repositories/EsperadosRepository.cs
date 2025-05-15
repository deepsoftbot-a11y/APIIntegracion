using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Serilog;

namespace AppAPITecnipesaConnect.Infrastructure.Repositories
{
    public class EsperadosRepository : IEsperadosRepository
    {
        private readonly BD_TCEntities _dbContext;
        private readonly ILogger _logger = Log.ForContext<EsperadosRepository>();

        public EsperadosRepository(BD_TCEntities dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<List<RFID_ESPERADO>> GetAllAsync()
        {
            try
            {
                _logger.Information("Obteniendo todos los esperados");
                return await _dbContext.RFID_ESPERADO.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener todos los esperados");
                throw new Exception("Error al obtener los esperados", ex);
            }
        }

        public async Task<RFID_ESPERADO> GetByIdAsync(int id)
        {
            try
            {
                _logger.Information("Obteniendo esperado con ID: {Id}", id);
                return await _dbContext.RFID_ESPERADO.FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener esperado con ID: {Id}", id);
                throw new Exception($"Error al obtener esperado con ID: {id}", ex);
            }
        }

        public async Task<List<RFID_ESPERADO>> GetByFolioAsync(string folio)
        {
            if (string.IsNullOrEmpty(folio))
                throw new ArgumentException("El folio no puede estar vacío", nameof(folio));

            try
            {
                _logger.Information("Obteniendo esperados para el folio: {Folio}", folio);
                return await _dbContext.RFID_ESPERADO
                    .Where(e => e.FOL_Folio == folio)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener esperados para el folio: {Folio}", folio);
                throw new Exception($"Error al obtener esperados para el folio: {folio}", ex);
            }
        }

        public async Task<RFID_ESPERADO> CreateAsync(RFID_ESPERADO esperado)
        {
            if (esperado == null)
                throw new ArgumentNullException(nameof(esperado));

            try
            {
                _logger.Information("Creando nuevo esperado para el folio: {Folio}", esperado.FOL_Folio);
                _dbContext.RFID_ESPERADO.Add(esperado);
                await _dbContext.SaveChangesAsync();
                _logger.Information("Esperado creado exitosamente con ID: {Id}", esperado.ESP_Id);
                return esperado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear esperado para el folio: {Folio}", esperado.FOL_Folio);
                throw new Exception("Error al crear esperado", ex);
            }
        }

        public async Task<List<RFID_ESPERADO>> CreateEsperados(List<RFID_ESPERADO> esperados)
        {
            if (esperados == null || !esperados.Any())
                throw new ArgumentException("La lista de esperados no puede estar vacía", nameof(esperados));

            using (var transaction = _dbContext.Database.BeginTransaction())
            {
                try
                {
                    _logger.Information("Iniciando creación de {Cantidad} esperados", esperados.Count);
                    
                    _dbContext.RFID_ESPERADO.AddRange(esperados);
                    await _dbContext.SaveChangesAsync();
                    
                    transaction.Commit();
                    
                    _logger.Information("Esperados creados exitosamente");
                    return esperados;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.Error(ex, "Error al crear esperados");
                    throw new Exception("Error al crear esperados", ex);
                }
            }
        }

        public async Task<RFID_ESPERADO> UpdateAsync(RFID_ESPERADO esperado)
        {
            if (esperado == null)
                throw new ArgumentNullException(nameof(esperado));

            try
            {
                _logger.Information("Actualizando esperado con ID: {Id}", esperado.ESP_Id);
                _dbContext.Entry(esperado).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                _logger.Information("Esperado actualizado exitosamente");
                return esperado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar esperado con ID: {Id}", esperado.ESP_Id);
                throw new Exception("Error al actualizar esperado", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.Information("Eliminando esperado con ID: {Id}", id);
                var esperado = await _dbContext.RFID_ESPERADO.FindAsync(id);
                if (esperado != null)
                {
                    _dbContext.RFID_ESPERADO.Remove(esperado);
                    await _dbContext.SaveChangesAsync();
                    _logger.Information("Esperado eliminado exitosamente");
                }
                else
                {
                    _logger.Warning("No se encontró el esperado con ID: {Id}", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al eliminar esperado con ID: {Id}", id);
                throw new Exception("Error al eliminar esperado", ex);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            try
            {
                return await _dbContext.RFID_ESPERADO.AnyAsync(e => e.ESP_Id == id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar existencia de esperado con ID: {Id}", id);
                throw new Exception("Error al verificar existencia de esperado", ex);
            }
        }
    }
} 