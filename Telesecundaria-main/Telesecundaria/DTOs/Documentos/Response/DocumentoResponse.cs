namespace Telesecundaria.DTOs.Documentos.Response
{
    public class DocumentoResponse
    {
        public string ClaveDocumento { get; set; }
        public string ArchivoUrl { get; set; }
        public string Estado { get; set; }
        public DateTime FechaSubida { get; set; }
        public string ClaveExpediente { get; set; }
        public string ClaveTipoDocumento { get; set; }
        public string NombreTipoDocumento { get; set; }
    }
}
