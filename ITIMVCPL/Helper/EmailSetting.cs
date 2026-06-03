using AspNetCoreGeneratedDocument;
using BLL.Setting;
using DAL.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace ITIMVCPL.Helper
{
    public class EmailSetting
    {
        private readonly EmailConfigure _setting;
        public EmailSetting(IOptions<EmailConfigure> setting)
        {
            _setting = setting.Value;
        }




        public void SendEmail(Email email)
        {
            var sender = new SmtpClient(_setting.Host, 587);
            sender.EnableSsl = _setting.EnableSsl;
            sender.Credentials = new NetworkCredential(_setting.UserName, _setting.Password);
            sender.Send(_setting.UserName, email.To, email.Subject, email.Body);
        }
    }
}
