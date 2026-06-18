using Telesecundaria.DTOs.Documentos.Request;
using Telesecundaria.DTOs.Documentos.Response;
using Telesecundaria.Models;
using Telesecundaria.Repositories.Interfaces;
using Telesecundaria.Services.Interfaces;

namespace Telesecundaria.Services.Implementations
{
    public class DocumentoServices : IDocumentoServices
    {

        private readonly IDocumentosRepository _repository;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _http;

        public DocumentoServices(IDocumentosRepository repository, IWebHostEnvironment env, IHttpContextAccessor http)
        {
            _repository = repository;
            _env = env;
            _http = http;

        }

        public async Task<IEnumerable<DocumentosEntity>> GetAllAsync()
        {
            var documento = await _repository.GetAllAsync();
            return documento;

        }

        public async Task<DocumentosEntity?> GetByIdAsync(string claveDocumento)
        {
            if (string.IsNullOrWhiteSpace(claveDocumento))
                throw new ArgumentException("la clave documento es obligatorio");

            var documento = await _repository.GetByIdAsync(claveDocumento);
            return documento;
        }


        public async Task<DocumentosEntity> CreateAsync(DocumentoCreateRequest request)
        {
            return await _repository.CreateAsync(request);
        }

        public async Task<DocumentoResponse> UploadAsync(DocumentoCreateRequest request)
        {
            //validacion
            if (request.Archivo == null || request.Archivo.Length == 0)
                throw new ArgumentException("El archivo no puede estar vacío.");

            var ext = Path.GetExtension(request.Archivo.FileName).ToLowerInvariant();
            if (ext != ".pdf")
                throw new ArgumentException("Solo se permiten archivos PDF.");

            // 2. se crea wwwroot/uploads/expedientes
            var carpetaFisica = Path.Combine(_env.WebRootPath, "uploads", "expedientes");
            Directory.CreateDirectory(carpetaFisica);

            // 3. Nombre único del archivo: a1b2c3d4.pdf
            var nombreArchivo = $"{Guid.NewGuid():N}{ext}";
            var rutaFisica = Path.Combine(carpetaFisica, nombreArchivo);

            //Guardar PDF 
            await using var stream = new FileStream(rutaFisica, FileMode.Create);
            await request.Archivo.CopyToAsync(stream);

            // 5. Construye la  URL
            var ctx = _http.HttpContext!;
            var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
            request.ArchivoUrl = $"{baseUrl}/uploads/expedientes/{nombreArchivo}";
            // Resultado: http://localhost:5234/uploads/expedientes/a1b2c3d4.pdf

            // 6. Llama el SP
            var entidad = await _repository.CreateAsync(request);

            return new DocumentoResponse
            {
                ClaveDocumento = entidad.ClaveDocumento,
                ArchivoUrl = entidad.ArchivoUrl,
                Estado = entidad.Estado,
                FechaSubida = entidad.FechaSubida,
                ClaveExpediente = entidad.ClaveExpediente,
                ClaveTipoDocumento = entidad.ClaveTipoDocumento,
                NombreTipoDocumento = entidad.TipoDocumento?.NombreDocumento ?? ""
            };
        }


    }
}
