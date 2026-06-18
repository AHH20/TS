

namespace Telesecundaria.DTOs.Documentos.Request
   
{
    public class DocumentoCreateRequest
    {
        public string ClaveExpediente { get; set; }

        public string NombreTipoDocumento { get; set; }

        public IFormFile Archivo {  get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        internal string ArchivoUrl { get; set; }

    }
}
