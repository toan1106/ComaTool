using System;
namespace CommaLicense
{
    public class Customer
    {
        public string CustomerId { get; set; } // Mã khách hàng
        public string Name { get; set; } // Tên khách hàng
        public string Email { get; set; } // Email khách hàng

        public DateTime ActivationDate { get; set; } // Ngày kích hoạt
        public DateTime ExpiryDate { get; set; } // Ngày hết hạn
        public int UsageDurationInDays { get; set; } // Thời gian sử dụng (số ngày)
        public bool IsTrial { get; set; } // Trạng thái: true nếu là trial, false nếu đã mua

        public Customer(string customerId, string name, string email, DateTime activationDate, int usageDurationInDays, bool isTrial)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            ActivationDate = activationDate;
            UsageDurationInDays = usageDurationInDays;
            IsTrial = isTrial;
            ExpiryDate = activationDate.AddDays(usageDurationInDays); // Tự động tính ngày hết hạn
        }

        /// <summary>
        /// Kiểm tra tài khoản đã hết hạn hay chưa
        /// </summary>
        /// <returns>True nếu tài khoản còn hạn, False nếu đã hết hạn</returns>
        public bool IsAccountValid()
        {
            return DateTime.Now <= ExpiryDate;
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết của khách hàng
        /// </summary>
        /// <returns>Chuỗi thông tin chi tiết</returns>
        public override string ToString()
        {
            return $"CustomerId: {CustomerId}, Name: {Name}, Email: {Email}, " +
                   $"ActivationDate: {ActivationDate:yyyy-MM-dd}, ExpiryDate: {ExpiryDate:yyyy-MM-dd}, " +
                   $"UsageDuration: {UsageDurationInDays} days, IsTrial: {IsTrial}, " +
                   $"AccountValid: {IsAccountValid()}";
        }
    }
}
