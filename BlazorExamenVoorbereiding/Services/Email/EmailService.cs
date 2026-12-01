using BlazorExamenVoorbereiding.Models;
using BlazorExamenVoorbereiding.Services.Email;
using MailKit.Net.Smtp;
using MimeKit;
using System.Text;


namespace BlazorExamenVoorbereiding.Services.Email
{

    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string message);

        Task SendPasswordChangedEmailAsync(string email, DateTime _timeNow);

        Task SendWelkomEmailAsync(string email);

        Task SendForgotPasswordEmailAsync(string email, string code);

        Task SendTwoFactorCodeEmailAsync(string email, string code);


    }


    public class EmailService : IEmailService
    {

        private const string From = "lekkerbiertje0@gmail.com";
        private const string SmtpServer = "smtp.gmail.com";
        private const int Port = 587;
        private const string Username = "lekkerbiertje0@gmail.com";
        private const string Password = "kvnd bqoz meop ixrv";


        public async Task SendEmailAsync(string to, string subject, string htmlBody)
        {
            try
            {
                var email = new MimeMessage();

                email.From.Add(new MailboxAddress("Team FOH", From));
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;
                email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlBody };

                using var smtp = new SmtpClient();

                await smtp.ConnectAsync(SmtpServer, Port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(Username, Password);
                await smtp.SendAsync(new MailKit.SendRequest(email));
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        public async Task SendPasswordChangedEmailAsync(string email, DateTime _timeNow)
        {
            try
            {
                const string subject = "FOH - Je wachtwoord is gewijzigd";  


                var message = $@"
            <!DOCTYPE html>
            <html lang='nl'>
            <head>
                <meta charset='UTF-8'>
                <title>Wachtwoord gewijzigd</title>
        <style>
            body {{
                font-family: Roboto, Arial, sans-serif;
                color: #374151;
                background-color: #f3f4f6;
                padding: 20px;
            }}
            .container {{
                background-color: #ffffff;
                padding: 30px;
                border-radius: 12px;
                max-width: 520px;
                margin: auto;
                box-shadow: 0 10px 30px rgba(0,0,0,0.06);
                border: 1px solid #e5e7eb;
                border-top: 4px solid #4f46e5;
            }}
            .logo {{
                font-size: 18px;
                font-weight: bold;
                color: #111827;
                letter-spacing: 1px;
                margin-bottom: 15px;
            }}
            h2 {{
                color: #111827;
                font-weight: 600;
            }}
            .notice {{
                background-color: #f3f4f6;
                border-left: 3px solid #4f46e5;
                padding: 12px 14px;
                border-radius: 4px;
                margin: 20px 0;
            }}
            p {{
                color: #374151;
                line-height: 1.6;
            }}
            strong {{
                color: #111827;
            }}
            .footer {{
                margin-top: 30px;
                font-size: 12px;
                color: #6b7280;
                border-top: 1px solid #e5e7eb;
                padding-top: 15px;
            }}
        </style>
            </head>
            <body>
                <div class='container'>
                    <div class='logo'>FOH</div>
                    <h2>Wachtwoord gewijzigd</h2>
                    <p>Hallo,</p>
                    <p>Het wachtwoord van je FOH-account is gewijzigd op <strong>{_timeNow:dd-MM-yyyy HH:mm}</strong>.</p>
                    <p>Heb je dit zelf gedaan? Dan hoef je verder niets te doen.</p>
                    <div class='notice'>Heb je dit <strong>niet</strong> zelf gedaan? Neem dan direct contact op met de beheerder van je organisatie.</div>
                    <p>Met vriendelijke groet,<br>Team FOH</p>
                    <div class='footer'>
                        Dit is een automatisch bericht, je kunt hier niet op reageren.<br>
                        © 2026 BlazorExamenVoorbereiding. Alle rechten voorbehouden.
                    </div>
                </div>
            </body>
            </html>";

                await SendEmailAsync(email, subject, message); //JON: send the mail
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
            }
        }

        public async Task SendForgotPasswordEmailAsync(string email, string code)
        {
            try
            {
                const string subject = "FOH - Wachtwoord herstellen";  
                                                                     
                var message = $@"
    <!DOCTYPE html>
    <html lang='nl'>
    <head>
        <meta charset='UTF-8'>
        <title>Herstelcode</title>
        <style>
            body {{
                font-family: Roboto, Arial, sans-serif;
                color: #374151;
                background-color: #f3f4f6;
                padding: 20px;
            }}
            .container {{
                background-color: #ffffff;
                padding: 30px;
                border-radius: 12px;
                max-width: 520px;
                margin: auto;
                box-shadow: 0 10px 30px rgba(0,0,0,0.06);
                border: 1px solid #e5e7eb;
                border-top: 4px solid #4f46e5;
            }}
            .logo {{
                font-size: 18px;
                font-weight: bold;
                color: #111827;
                letter-spacing: 1px;
                margin-bottom: 15px;
            }}
            h2 {{
                color: #111827;
                font-weight: 600;
            }}
            .code {{
                font-family: Consolas, Menlo, monospace;
                font-size: 28px;
                font-weight: bold;
                background-color: #eef2ff;
                color: #4f46e5;
                padding: 15px;
                border-radius: 8px;
                text-align: center;
                margin: 20px 0;
                letter-spacing: 8px;
                border: 1px solid #4f46e5;
            }}
            p {{
                color: #374151;
                line-height: 1.6;
            }}
            strong {{
                color: #111827;
            }}
            .footer {{
                margin-top: 30px;
                font-size: 12px;
                color: #6b7280;
                border-top: 1px solid #e5e7eb;
                padding-top: 15px;
            }}
        </style>
    </head>
    <body>
        <div class='container'>
            <div class='logo'>FOH</div>
            <h2>Wachtwoord herstellen</h2>
            <p>Hallo,</p>
            <p>We hebben een verzoek ontvangen om het wachtwoord van je FOH-account te herstellen. Gebruik de onderstaande code:</p>
            <div class='code'>{code}</div>
            <p>Deze code is <strong>1 uur geldig</strong>.</p>
            <p>Heb je geen nieuw wachtwoord aangevraagd? Dan kun je deze e-mail negeren, je wachtwoord blijft ongewijzigd.</p>
            <p>Met vriendelijke groet,<br>Team FOH</p>
            <div class='footer'>
                Dit is een automatisch bericht, je kunt hier niet op reageren.<br>
                © 2026 BlazorExamenVoorbereiding. Alle rechten voorbehouden.
            </div>
        </div>
    </body>
    </html>";
                await SendEmailAsync(email, subject, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
            }
        }

        public async Task SendTwoFactorCodeEmailAsync(string email, string code)
        {
            const string subject = "FOH - Je verificatiecode";
            var message = $@"
    <!DOCTYPE html>
    <html lang='nl'>
    <head>
        <meta charset='UTF-8'>
        <title>Verificatiecode</title>
        <style>
            body {{
                font-family: Roboto, Arial, sans-serif;
                color: #374151;
                background-color: #f3f4f6;
                padding: 20px;
            }}
            .container {{
                background-color: #ffffff;
                padding: 30px;
                border-radius: 12px;
                max-width: 520px;
                margin: auto;
                box-shadow: 0 10px 30px rgba(0,0,0,0.06);
                border: 1px solid #e5e7eb;
                border-top: 4px solid #4f46e5;
            }}
            .logo {{
                font-size: 18px;
                font-weight: bold;
                color: #111827;
                letter-spacing: 1px;
                margin-bottom: 15px;
            }}
            h2 {{
                color: #111827;
                font-weight: 600;
            }}
            .code {{
                font-family: Consolas, Menlo, monospace;
                font-size: 28px;
                font-weight: bold;
                background-color: #eef2ff;
                color: #4f46e5;
                padding: 15px;
                border-radius: 8px;
                text-align: center;
                margin: 20px 0;
                letter-spacing: 8px;
                border: 1px solid #4f46e5;
            }}
            .notice {{
                background-color: #f3f4f6;
                border-left: 3px solid #4f46e5;
                padding: 12px 14px;
                border-radius: 4px;
                margin: 20px 0;
            }}
            p {{
                color: #374151;
                line-height: 1.6;
            }}
            strong {{
                color: #111827;
            }}
            .footer {{
                margin-top: 30px;
                font-size: 12px;
                color: #6b7280;
                border-top: 1px solid #e5e7eb;
                padding-top: 15px;
            }}
        </style>
    </head>
    <body>
        <div class='container'>
            <div class='logo'>FOH</div>
            <h2>Verificatiecode</h2>
            <p>Hallo,</p>
            <p>Gebruik de onderstaande code om verder te gaan:</p>
            <div class='code'>{code}</div>
            <p>Deze code is <strong>5 minuten geldig</strong> en kan maar één keer gebruikt worden.</p>
            <div class='notice'>Heb je deze code niet zelf aangevraagd? Wijzig dan direct je wachtwoord.</div>
            <p>Met vriendelijke groet,<br>Team FOH</p>
            <div class='footer'>
                Dit is een automatisch bericht, je kunt hier niet op reageren.<br>
                © 2026 BlazorExamenVoorbereiding. Alle rechten voorbehouden.
            </div>
        </div>
    </body>
    </html>";
            await SendEmailAsync(email, subject, message);
        }

        public async Task SendWelkomEmailAsync(string email)
        {
            try
            {

                const string subject = "Welkom bij FOH!";  
                var message = @"
				<!DOCTYPE html>
				<html lang='nl'>
				<head>
				    <meta charset='UTF-8'>
				    <title>Welkom bij FOH</title>
				    <style>
            body {
                font-family: Roboto, Arial, sans-serif;
                color: #374151;
                background-color: #f3f4f6;
                padding: 20px;
            }
            .container {
                background-color: #ffffff;
                padding: 30px;
                border-radius: 12px;
                max-width: 520px;
                margin: auto;
                box-shadow: 0 10px 30px rgba(0,0,0,0.06);
                border: 1px solid #e5e7eb;
                border-top: 4px solid #4f46e5;
            }
            .logo {
                font-size: 18px;
                font-weight: bold;
                color: #111827;
                letter-spacing: 1px;
                margin-bottom: 15px;
            }
            h2 {
                color: #111827;
                font-weight: 600;
            }
            p {
                color: #374151;
                line-height: 1.6;
            }
            strong {
                color: #111827;
            }
            .footer {
                margin-top: 30px;
                font-size: 12px;
                color: #6b7280;
                border-top: 1px solid #e5e7eb;
                padding-top: 15px;
            }
        </style>
				</head>
				<body>
				    <div class='container'>
                        <div class='logo'>FOH</div>
                        <h2>Welkom bij FOH!</h2>
                        <p>Hallo,</p>
                        <p>Welkom bij FOH! Je account is aangemaakt.</p>
                        <p>Via het platform zie je in welke voorstellingen je meespeelt, in welk operahuis en welke zaal ze plaatsvinden en wanneer je verwacht wordt.</p>
                        <p>Vul ook je profiel aan met je <strong>instrument(en)</strong> of <strong>stemtype</strong>, zodat je voor de juiste producties ingedeeld kunt worden.</p>
                        <p>Log in met het e-mailadres waarop je dit bericht ontvangt.</p>
                        <p>Met vriendelijke groet,<br>Team FOH</p>
                        <div class='footer'>
                            Dit is een automatisch bericht, je kunt hier niet op reageren.<br>
                            © 2026 BlazorExamenVoorbereiding. Alle rechten voorbehouden.
                        </div>
				    </div>
				</body>
				</html>";
                await SendEmailAsync(email, subject, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email: {ex.Message}");
            }

        }


    }
}
