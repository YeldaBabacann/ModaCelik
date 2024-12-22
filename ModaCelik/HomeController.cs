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
                // SMTP ayarlarını yapılandırmadan okuma
                var smtpHost = "smtp.gmail.com"; // Ayar dosyasından alınabilir
                var smtpPort = 587;
                var smtpUser = "info@modacelik.com"; // Mail adresi
                var smtpPass = "yourpassword"; // Güvenli bir şekilde saklanmalı

                var smtpClient = new SmtpClient(smtpHost)
                {
                    Port = smtpPort,
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true,
                };

                // Gönderilen form bilgilerini düzenleme
                var body = $@"
        Yeni bir iletişim formu gönderimi alındı:
        
        Ad: {name}
        E-posta: {email}
        Telefon: {telephone}
        Mesaj: 
        {message}

        Tarih: {DateTime.Now}
        IP Adresi: {Request.HttpContext.Connection.RemoteIpAddress}
    ";

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(smtpUser, "Moda Çelik İletişim"),
                    Subject = "Yeni İletişim Formu Gönderimi",
                    Body = body,
                    IsBodyHtml = false,
                };

                // Alıcı adresini ekleme
                mailMessage.To.Add("info@modacelik.com");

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