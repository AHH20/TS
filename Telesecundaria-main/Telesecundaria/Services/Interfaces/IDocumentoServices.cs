using Telesecundaria.DTOs.Documentos.Request;
using Telesecundaria.DTOs.Documentos.Response;
using Telesecundaria.Models;

namespace Telesecundaria.Services.Interfaces
{
    public interface IDocumentoServices
    {

        Task<IEnumerable<DocumentosEntity>> GetAllAsync();

        Task<DocumentosEntity?> GetByIdAsync(string claveDocumento);

        Task<DocumentosEntity> CreateAsync(DocumentoCreateRequest request);

        Task<DocumentoResponse> UploadAsync(DocumentoCreateRequest request);

    }
}
