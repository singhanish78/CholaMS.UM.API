using CholaMS.UM.API.Email;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CholaMS.UM.API.Models
{
    public class EmailNotification
    {
        private IConfiguration _Configuration;
        public EmailNotification(IConfiguration config)
        {
            _Configuration = config;
        }
        public void SendEmail(string ProviderName, string ProviderID, string Stage,string ProviderEmail)
        {
            string EmailText = string.Empty;
            string EmailSubjectText = string.Empty;
            try
            {

                // Credentials
                var credentials = new NetworkCredential(_Configuration.GetSection("AppSettings:UserId").Value, _Configuration.GetSection("AppSettings:Password").Value);

                switch (Stage)
                {
                    case "Registration":
                        EmailText = Email_temp.Registration;
                        EmailText = EmailText.Replace("<ProviderName>", ProviderName);
                        EmailText = EmailText.Replace("<ProviderID>", ProviderID);
                        EmailText = EmailText.Replace("<AppURL>", _Configuration.GetSection("AppSettings:AppURL").Value);
                        EmailText = EmailText.Replace("<Password>", _Configuration["Jwt:DefaultPassword"]);
                        EmailSubjectText = "Welcome to Chola MS – Provider Portal Application ";              
                        break;
                    case "Reset":
                        EmailText = Email_temp.ForgotPassword;
                        EmailText = EmailText.Replace("<ProviderName>", ProviderName);
                        EmailText = EmailText.Replace("<ProviderID>", ProviderID);
                        EmailText = EmailText.Replace("<AppURL>", _Configuration.GetSection("AppSettings:AppURL").Value);
                        EmailText = EmailText.Replace("<Password>", _Configuration["Jwt:DefaultPassword"]);
                        EmailSubjectText = "Password Reset Email for Chola MS – Provider Portal Application";
                        break;
                }

                SmtpClient smtp = new SmtpClient
                {
                    Host = _Configuration.GetSection("AppSettings:Host").Value,
                    Port = Convert.ToInt32(_Configuration.GetSection("AppSettings:Port").Value),
                };

                MailMessage message = new MailMessage();
                message.From = new MailAddress(_Configuration.GetSection("AppSettings:UserId").Value, _Configuration.GetSection("AppSettings:EmailAlias").Value);
                message.To.Add(ProviderEmail);
                message.Subject = EmailSubjectText;
                message.Body = EmailText;
                message.IsBodyHtml = true;
                smtp.Send(message);
            }
            catch (System.Exception ex)
            {
                WriteLog(ex.ToString(), ProviderEmail);
            }
           
        }
        public void WriteLog(string strLog , string Email)
        {
            StreamWriter log;
            FileStream fileStream = null;
            DirectoryInfo logDirInfo = null;
            FileInfo logFileInfo;
            strLog = Email + DateTime.Now.ToString() + "-" + strLog;
            string logFilePath = _Configuration.GetSection("AppSettings:LogPath").Value;
            logFilePath = logFilePath + "Log-" + "SMSEmail" + "-" + System.DateTime.Today.ToString("MM-dd-yyyy") + "." + "txt";
            logFileInfo = new FileInfo(logFilePath);
            logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
            if (!logDirInfo.Exists) logDirInfo.Create();
            if (!logFileInfo.Exists)
            {
                fileStream = logFileInfo.Create();
            }
            else
            {
                fileStream = new FileStream(logFilePath, FileMode.Append);
            }
            log = new StreamWriter(fileStream);
            log.WriteLine(strLog);
            log.Close();
        }
    }
}
