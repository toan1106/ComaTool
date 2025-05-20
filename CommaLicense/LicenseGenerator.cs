using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CommaLicense
{
    public static class LicenseGenerator
    {
        /// <summary>
        /// Tạo license từ thông tin khách hàng
        /// </summary>
        public static string GenerateLicense(Customer customer)
        {
            // Serialize thông tin khách hàng thành JSON
            string customerData = JsonSerializer.Serialize(customer);

            // Mã hóa dữ liệu để tạo license
            return LicenseHandler.Encrypt(customerData);
        }

        /// <summary>
        /// Giải mã và đọc thông tin license
        /// </summary>
        public static Customer ParseLicense(string license)
        {
            // Giải mã license
            string customerData = LicenseHandler.Decrypt(license);

            // Deserialize lại thành Customer object
            return JsonSerializer.Deserialize<Customer>(customerData);
        }
    }
}
