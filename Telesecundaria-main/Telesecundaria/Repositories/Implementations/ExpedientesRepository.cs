using Microsoft.EntityFrameworkCore;
using Npgsql;
using Telesecundaria.DTOs.Expedientes.Request;
using Telesecundaria.Models;
using Telesecundaria.Persistence;
using Telesecundaria.Repositories.Interfaces;

namespace Telesecundaria.Repositories.Implementations
{
    public class ExpedientesRepository : IExpedientesRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpedientesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExpedientesEntity>> GetAllAsync()
        {
            return await _context.Expedientes
                .Include(e => e.Documentos)
                .Include(e => e.Entrega)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ExpedientesEntity?> GetByIdAsync(string claveExpediente)
        {
            return await _context.Expedientes
                .Include(e => e.Documentos)
                .Include(e => e.Entrega)
                .FirstOrDefaultAsync(e => e.ClaveExpediente == claveExpediente);
        }


        public async Task<ExpedientesEntity> CreateAsync(ExpedienteCreateRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var parameters = new[]
                {
                    new NpgsqlParameter("p_nombre", NpgsqlTypes.NpgsqlDbType.Varchar)
                        {Value = request.Nombre },

                    new NpgsqlParameter("p_apellido_paterno", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = request.ApellidoPaterno },

                    new NpgsqlParameter("p_apellido_materno", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = (object?)request.ApellidoMaterno ?? DBNull.Value },

                    new NpgsqlParameter("p_curp", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = request.Curp },

                    new NpgsqlParameter("p_tipo_titular", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = request.TipoTitular },

                    new NpgsqlParameter("p_claveEntrega", NpgsqlTypes.NpgsqlDbType.Varchar)
                        { Value = (object?)request.ClaveEntrega ?? DBNull.Value }

                };

                await _context.Database.ExecuteSqlRawAsync(
                    @"CALL sp_insertar_expediente(
                    @p_nombre,
                    @p_apellido_paterno,
                    @p_apellido_materno,
                    @p_curp,
                    @p_tipo_titular,
                    @p_claveEntrega

                    )",
                    parameters
                    );

                await transaction.CommitAsync();

                var expedienteCreado = await _context.Expedientes
                    .Include(e => e.Documentos)
                    .Include(e => e.Entrega)
                    .FirstOrDefaultAsync(e => e.Curp == request.Curp.ToUpper().Trim());

                return expedienteCreado!;
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error al crear expediente: {ex.Message}", ex);
            }

        }

        public async Task UpdateAsync(string claveExpediente, ExpedienteUpdateRequest request)
        {
            var expediente = await _context.Expedientes
                .FirstOrDefaultAsync(e => e.ClaveExpediente == claveExpediente);

            if (expediente == null) return;


            expediente.Nombre = request.Nombre.ToUpper().Trim();
            expediente.ApellidoPaterno = request.ApellidoPaterno.ToUpper().Trim();
            expediente.ApellidoMaterno = request.ApellidoMaterno?.ToUpper().Trim();
            expediente.Curp = request.Curp.ToUpper().Trim();

            _context.Expedientes.Update(expediente);
            await _context.SaveChangesAsync();

        }


        public async Task DeleteAsync(string claveExpediente)
        {
            var expediente = await _context.Expedientes
                .FirstOrDefaultAsync(e => e.ClaveExpediente == claveExpediente);

            if (expediente == null) return;

            _context.Expedientes.Remove(expediente);
            await _context.SaveChangesAsync();
        }


    }
}
