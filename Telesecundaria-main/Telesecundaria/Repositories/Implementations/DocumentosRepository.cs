using Microsoft.EntityFrameworkCore;
using Npgsql;
using Telesecundaria.DTOs.Documentos.Request;
using Telesecundaria.Models;
using Telesecundaria.Persistence;
using Telesecundaria.Repositories.Interfaces;

namespace Telesecundaria.Repositories.Implementations
{
    public class DocumentosRepository : IDocumentosRepository
    {
        private readonly ApplicationDbContext _context;

        public DocumentosRepository(ApplicationDbContext context)
        {

            _context = context;

        }

        public async Task<IEnumerable<DocumentosEntity>> GetAllAsync()
        {
            return await _context.Documentos
                .Include(e => e.Expediente)
                .Include(e => e.TipoDocumento)
                .ToListAsync();
        }

        public async Task<DocumentosEntity?> GetByIdAsync(string claveDocumento)
        {
            return await _context.Documentos
                .Include (e => e.Expediente)
                .Include (e => e.TipoDocumento)
                .FirstOrDefaultAsync(e => e.ClaveDocumento == claveDocumento);
        }


        public  async Task<DocumentosEntity> CreateAsync(DocumentoCreateRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var parameters = new[]
                {
                    new NpgsqlParameter("p_archivo_url", NpgsqlTypes.NpgsqlDbType.Varchar)
                    {Value = request.ArchivoUrl },

                    new NpgsqlParameter("p_claveExpediente", NpgsqlTypes.NpgsqlDbType.Varchar)
                    {Value = request.ClaveExpediente },

                    new NpgsqlParameter("p_nombreTipoDocumento", NpgsqlTypes.NpgsqlDbType.Varchar)
                    {Value = request.NombreTipoDocumento }

                };

                await _context.Database.ExecuteSqlRawAsync(
                    @"CALL sp_insertar_documento(
                    @p_archivo_url,
                    @p_claveExpediente,
                    @p_nombreTipoDocumento

                    )",
                    parameters
                    );
                await transaction.CommitAsync();

                var documentoCreado = await _context.Documentos
                    .Include(e => e.Expediente)
                    .Include(e => e.TipoDocumento)
                    .FirstOrDefaultAsync(d => d.ClaveExpediente == request.ClaveExpediente && d.ArchivoUrl == request.ArchivoUrl);

                return documentoCreado!;

            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"Error al subir documento: {ex.Message}", ex);
            }
        }
    }
}
