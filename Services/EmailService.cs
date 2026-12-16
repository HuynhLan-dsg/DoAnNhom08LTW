using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace DoAnNhom08LTW.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendOtpEmail(string email, string otp)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("EXCLUSIVE Store", _configuration["EmailSettings:Email"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = "Xác thực tài khoản";
            message.Body = new TextPart("plain")
            {
                Text = $"Mã OTP của bạn là: {otp}"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Email"],
                _configuration["EmailSettings:Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

        public async Task SendInvoiceEmailAsync(string toEmail, string customerName, int orderId, decimal totalAmount, string itemsHtml)
        {
            var senderEmail = _configuration["EmailSettings:Email"];
            var senderPassword = _configuration["EmailSettings:Password"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("EXCLUSIVE Store", senderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = $"[EXCLUSIVE] Hóa đơn thanh toán đơn hàng #DH{orderId:D4}";

            string htmlBody = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; border: 1px solid #eee; padding: 20px; border-radius: 8px;'>
                    <h2 style='color: #DB4444; text-align: center;'>HÓA ĐƠN THANH TOÁN ĐIỆN TỬ</h2>
                    <p>Xin chào <strong>{customerName}</strong>,</p>
                    <p>Cảm ơn bạn đã mua sắm tại <strong>EXCLUSIVE Store</strong>. Đơn hàng <strong>#DH{orderId:D4}</strong> của bạn đã được thanh toán thành công.</p>
                    <table style='width: 100%; border-collapse: collapse; margin: 15px 0;'>
                        <thead>
                            <tr style='background: #f8f9fa; border-bottom: 2px solid #ddd;'>
                                <th style='padding: 8px; text-align: left;'>Sản phẩm</th>
                                <th style='padding: 8px; text-align: center;'>SL</th>
                                <th style='padding: 8px; text-align: right;'>Thành tiền</th>
                            </tr>
                        </thead>
                        <tbody>
                            {itemsHtml}
                        </tbody>
                    </table>
                    <h3 style='text-align: right; color: #DB4444;'>Tổng thanh toán: {totalAmount:N0} VNĐ</h3>
                    <p style='font-size: 13px; color: #666;'>Thời gian thanh toán: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                </div>";

            message.Body = new TextPart("html")
            {
                Text = htmlBody
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(senderEmail, senderPassword);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}