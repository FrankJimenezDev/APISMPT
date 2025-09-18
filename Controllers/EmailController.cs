using Microsoft.AspNetCore.Mvc;
using EmailSmtp.Services;
using EmailsRequest.Models;

namespace EmailSmtp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly EmailService _emailService;

        public EmailController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("enviar")]
        public async Task<IActionResult> EnviarCorreo([FromBody] EmailRequest request)
        {
            if (request == null)
                return BadRequest("El body no puede estar vacío.");
            try
            {
                await _emailService.SendEmailAsync(request.Destinatario, request.Asunto, request.Mensaje);
                return Ok("Correo enviado con éxito ✅");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error al enviar el correo: {ex}");
                return StatusCode(500, $"Error al enviar el correo: {ex.Message}");
            }
            
        }
    }
}
