using System.Net;
using System.Net.Mail;

namespace InventoryManagementSystem.Helpers
{
    public static class EmailHelper
    {

        public static void SendEmail(string toEmail, string subject, string body)
        {

            MailMessage mail = new MailMessage();

            mail.From = new MailAddress("onlineinventorymanagementsyste@gmail.com");

            mail.To.Add(toEmail);

            mail.Subject = subject;

            mail.Body = body;

            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();

            smtp.Host = "smtp.gmail.com";

            smtp.Port = 587;

            smtp.EnableSsl = true;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.UseDefaultCredentials = false;

            smtp.Credentials = new NetworkCredential(
                "onlineinventorymanagementsyste@gmail.com",
                "vqrfwriwxdczohrw"
               
            );

            smtp.Send(mail);

        }


    }
}
