using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace CinemaBooking
{
    public partial class Controller
    {
        // SHA-256 uppercase hex (matches HASHBYTES('SHA2_256', ...) in SQL)
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public DataTable Login(string username, string password)
        {
            string query = "SELECT AccountID, Username, FullName, Role FROM Account " +
                           "WHERE Username = @Username AND PasswordHash = @Hash AND IsActive = 1;";
            var p = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Hash", HashPassword(password) }
            };
            return dbMan.ExecuteReader(query, p);
        }

        public bool UsernameExists(string username)
        {
            string query = "SELECT COUNT(*) FROM Account WHERE Username = @Username;";
            var p = new Dictionary<string, object> { { "@Username", username } };
            object result = dbMan.ExecuteScalar(query, p);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public int SignUp(string username, string password, string fullName, string email, string phone)
        {
            string query = "INSERT INTO Account (Username, PasswordHash, FullName, Email, Phone, Role) " +
                           "VALUES (@Username, @Hash, @FullName, @Email, @Phone, 'CUSTOMER');";
            var p = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Hash", HashPassword(password) },
                { "@FullName", fullName },
                { "@Email", email },
                { "@Phone", phone == "" ? null : phone }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        // Returns 1 if old password matched and was updated, 0 otherwise
        public int ChangePassword(int accountId, string oldPassword, string newPassword)
        {
            string query = "UPDATE Account SET PasswordHash = @NewHash " +
                           "WHERE AccountID = @AccountID AND PasswordHash = @OldHash AND IsActive = 1;";
            var p = new Dictionary<string, object>
            {
                { "@AccountID", accountId },
                { "@OldHash", HashPassword(oldPassword) },
                { "@NewHash", HashPassword(newPassword) }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public int CreateStaffAccount(string username, string password, string fullName, string email,
                                      string phone, string role, int adminAccountId)
        {
            if (role != "CLERK" && role != "ADMIN")
                return 0;

            string query = "INSERT INTO Account (Username, PasswordHash, FullName, Email, Phone, Role, CreatedByAccountID) " +
                           "VALUES (@Username, @Hash, @FullName, @Email, @Phone, @Role, @AdminID);";
            var p = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Hash", HashPassword(password) },
                { "@FullName", fullName },
                { "@Email", email },
                { "@Phone", phone == "" ? null : phone },
                { "@Role", role },
                { "@AdminID", adminAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        public DataTable GetStaffAccountList()
        {
            string query = "SELECT a.AccountID, a.FullName AS [Name], a.Username, a.Role, " +
                           "CASE WHEN a.IsActive = 1 THEN 'Active' ELSE 'Deactivated' END AS Status, " +
                           "a.Email, a.Phone, ISNULL(c.FullName, '-') AS [Created By] " +
                           "FROM Account a " +
                           "LEFT JOIN Account c ON c.AccountID = a.CreatedByAccountID " +
                           "WHERE a.Role IN ('CLERK', 'ADMIN') " +
                           "ORDER BY a.Role, a.FullName;";
            return dbMan.ExecuteReader(query);
        }

        public int DeactivateAccount(int targetAccountId, int adminAccountId)
        {
            string query = "EXEC sp_DeactivateAccount @TargetAccountID, @ActorAccountID;";
            var p = new Dictionary<string, object>
            {
                { "@TargetAccountID", targetAccountId },
                { "@ActorAccountID", adminAccountId }
            };
            return dbMan.ExecuteNonQuery(query, p);
        }
    }
}
