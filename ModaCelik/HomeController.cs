using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Net.Mail;

namespace ModaCelik.wwwroot
{
    public class HomeController : Controller
    {
        [HttpPost]
        [Route("Home/sendEmail")]
        public IActionResult SendEmail(string name, string email, string telephone, string message)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("anil.babacan@modacelik.com", "gkzodbjjlbjrvdui"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("yeldababacan@hotmail.com"),
                    Subject = "Yeni İletişim Formu Gönderimi",
                    Body = $"Ad: {name}\nE-posta: {email}\nTelefon: {telephone}\nMesaj: {message}",
                    IsBodyHtml = false,
                };

                mailMessage.To.Add("arslanyelda@hotmail.com");

                smtpClient.Send(mailMessage);
                return Ok("Mesaj başarıyla gönderildi.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Hata oluştu: {ex.Message}, İç Hata: {ex.InnerException?.Message}");
            }
        }

    }
}