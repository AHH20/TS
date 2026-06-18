using Microsoft.AspNetCore.Mvc;
using Telesecundaria.DTOs.Documentos.Request;
using Telesecundaria.Models;
using Telesecundaria.Services.Interfaces;

namespace Telesecundaria.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DocumentosController :ControllerBase
    {
        private readonly IDocumentoServices _service;

        public DocumentosController(IDocumentoServices service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var documentos = await _service.GetAllAsync();
            return Ok(documentos ?? new List<DocumentosEntity>());
        }

        [HttpGet("ConsultarDocumento/{claveDocumento}")]
        public async Task<IActionResult> GetById(string claveDocumento)
        {
            var documento = await _service.GetByIdAsync(claveDocumento);
            if (documento == null)
                return NotFound(new { Mensaje = $"No existe el documento con clave {claveDocumento}" });
            return Ok(documento);
        }

        [HttpPost("SubirDocumento")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] DocumentoCreateRequest request)
        {
            try
            {
                var nuevoDocumento = await _service.UploadAsync(request);
                return CreatedAtAction(nameof(GetById),
                    new { claveDocumento = nuevoDocumento.ClaveDocumento }, nuevoDocumento);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return Conflict(new { Mensaje = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}
