using Telesecundaria.DTOs.Documentos.Request;
using Telesecundaria.Models;

namespace Telesecundaria.Repositories.Interfaces
{
    public interface IDocumentosRepository
    {

        Task<IEnumerable<DocumentosEntity>> GetAllAsync();

        Task<DocumentosEntity?> GetByIdAsync(string claveDocumento);

        Task<DocumentosEntity> CreateAsync(DocumentoCreateRequest request);


    }
}
