using System;
using System.Net.Mail;
using System.Net.Mime;

namespace DG.Services
{
    public class MailerService
    {
        private bool _mailer;
       
        public MailerService()
        {
            _mailer = true;
        }
       
        public Boolean SendRegistationMail(string strTo, string strSubject, string strFulllName, string strUserName,  string Pwd, string loginUrl)
        {
            var sent = false;
            if (_mailer)
            {
                var bodyString = "<p>Dear " + strFulllName + ",<br />Your account information for DG are given below. Please change your password after first login as soon as possible..<br />{0}<br/>{1}<br/>{2}";
                string userInfoTable = "<table cellspacing='0' cellpadding='5' border='0''><tr><td>Username : </td><td>" + strUserName + "</td></tr><tr><td>Password : </td><td>" + Pwd + "</td></tr></table>";
              
                string loginLink = "<a href='"+ loginUrl + "' target='_blank' style='text-decoration:none;vertical-align:top;' ><span style='font-size:16px;min-width:200px;background-color:#19ab58;line-height:42px;display:inline-block;color:white;border-radius:4px;text-align:center;margin-top:10px;padding:0 8px;'>click here to login</span></a>";
                string  note= "<br /><p style='color:red;font-size: 8.5pt; '><b>[N.B:This is system generated mail not required to reply.]</b></p>";
                var body = string.Format(bodyString, userInfoTable, loginLink, note);

                //mailer
                var message = new MailMessage();
                message.To.Add(new MailAddress(strTo));
                message.Subject = strSubject;
                sent = SendMail(body, message);
            }
            return sent;
        }

        public bool SendApprovalMail(string to, string subject, string mailBody, string url, string userFullName,string title)
        {
            var sent = false;
            if (_mailer)
            {
                var bodyString = "<p>Dear " + userFullName + ",<br /> <br/><h4>"+title+ "...</h4><br />" +
                    "<a href='" + url + "' target='_blank' style='text-decoration:none;vertical-align:top;' ><span style='font-size:16px;min-width:200px;background-color:#19ab58;line-height:42px;display:inline-block;color:white;border-radius:4px;text-align:center;margin-top:10px;padding:0 8px;'>Click here for Details</span></a>" +
                    "<br /><p style='color:red;font-size: 8.5pt; '><b>[N.B:This is system generated mail not required to reply.]</b></p>";
                //mailer
                var message = new MailMessage();
                message.To.Add(new MailAddress(to));
                message.Subject = subject;
                sent = SendMail(bodyString, message);
            }
            return sent;
        }

        public Boolean SendPasswordChangeNotification(string strTo, string strSubject, string strFulllName, string strExpireDate)
        {
            var sent = false;
            if (_mailer)
            {
                var bodyString = "<p>Dear "+ strFulllName + ",<br />Your password validation period geting expired on "+ strExpireDate + " please change password as soon as possible.<br /><br/>";
                string note = "<br /><p style='color:red;font-size: 8.5pt; '><b>[N.B:This is system generated mail not required to reply.]</b></p>";
                var body = string.Format(bodyString, note);

                //mailer
                var message = new MailMessage();
                message.To.Add(new MailAddress(strTo));
                message.Subject = strSubject;
                sent = SendMail(body, message);
            }
            return sent;
        }
        public Boolean SendMail(string To, string CC, string Subject, string MailBody)
        {
            var message = new MailMessage();
            message.To.Add(new MailAddress(To));
            if(!string.IsNullOrEmpty(CC)){
                message.CC.Add(new MailAddress(CC));
            }
            message.Subject = Subject;
            return SendMail(MailBody, message);
        }
       public Boolean SendMail(string body, MailMessage message)
        {
               // string logoPath = Server.MapPath("~/Content/images/company-logo.png"); // my logo is placed in images folder
               // LinkedResource logo = new LinkedResource(logoPath);
                //logo.ContentId = "companylogo";

                //now do the HTML formatting
                AlternateView av1 = AlternateView.CreateAlternateViewFromString(
                      "<html><body>" +
                      "<br></body></html>" + body,
                      null, MediaTypeNames.Text.Html);

                //now add the AlternateView
                //av1.LinkedResources.Add(logo);

                //now append it to the body of the mail
                message.AlternateViews.Add(av1);
                message.IsBodyHtml = true;
           
                using (var smtp = new SmtpClient())
                {
                 smtp.Send(message);
                  return true;
            }
         
        }
    }
        
    
}
