using Dapper;
using SV22T1020704.DataLayers.Interfaces;
using SV22T1020704.Models.Security;

namespace SV22T1020704.DataLayers.SQLServer
{
    /// <summary>
    /// Cài đặt các phép xử lý dữ liệu liên quan đến tài khoản khách hàng (đăng nhập Shop)
    /// trên SQL Server
    /// </summary>
    public class CustomerAccountRepository : BaseRepository, IUserAccountRepository
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối đến CSDL</param>
        public CustomerAccountRepository(string connectionString) : base(connectionString)
        {
        }
    /// <summary>
    /// Xác thực thông tin đăng nhập của khách hàng
    /// </summary>
    /// <param name="userName">Email đăng nhập</param>
    /// <param name="password">Mật khẩu</param>
    /// <returns>Thông tin tài khoản nếu hợp lệ, ngược lại null</returns>
    public async Task<UserAccount?> AuthorizeAsync(string userName, string password)
        {
            using var connection = GetConnection();

            var sql = @"SELECT CAST(CustomerID AS nvarchar(20)) AS UserId,
                           Email        AS UserName,
                           CustomerName AS DisplayName,
                           Email,
                           N''          AS Photo,
                           N''          AS RoleNames
                    FROM Customers
                    WHERE Email = @userName
                      AND Password = @password
                      AND IsLocked = 0";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(
                sql,
                new { userName, password }
            );
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản
        /// </summary>
        /// <param name="userName">Email tài khoản</param>
        /// <param name="password">Mật khẩu mới</param>
        /// <returns>true nếu đổi thành công</returns>
        public async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            using var connection = GetConnection();

            var sql = @"UPDATE Customers
                    SET Password = @password
                    WHERE Email = @userName";

            int rows = await connection.ExecuteAsync(
                sql,
                new { userName, password }
            );

            return rows > 0;
        }
    }

}
