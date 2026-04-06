using SV22T1020704.DataLayers.Interfaces;
using SV22T1020704.DataLayers.SQLServer;
using SV22T1020704.Models.Security;
using System;
using System.Threading.Tasks;

namespace SV22T1020704.BusinessLayers
{
    /// <summary>
    /// Các dịch vụ liên quan đến tài khoản người dùng
    /// </summary>
    public static class UserAccountService
    {
        private static readonly IUserAccountRepository employeeAccountDB;
        private static readonly IUserAccountRepository customerAccountDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static UserAccountService()
        {
            employeeAccountDB = new EmployeeAccountRepository(Configuration.ConnectionString);
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Xác thực tài khoản nhân viên (đăng nhập vào Admin)
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<UserAccount?> AuthorizeEmployeeAsync(string userName, string password)
        {
            return await employeeAccountDB.AuthorizeAsync(userName, password);
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản nhân viên
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<bool> ChangePasswordEmployeeAsync(string userName, string password)
        {
            return await employeeAccountDB.ChangePasswordAsync(userName, password);
        }

        /// <summary>
        /// Xác thực tài khoản khách hàng (đăng nhập vào Shop)
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<UserAccount?> AuthorizeCustomerAsync(string userName, string password)
        {
            return await customerAccountDB.AuthorizeAsync(userName, password);
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản khách hàng
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<bool> ChangePasswordCustomerAsync(string userName, string password)
        {
            return await customerAccountDB.ChangePasswordAsync(userName, password);
        }
    }
}
