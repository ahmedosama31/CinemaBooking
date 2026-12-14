using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace CinemaBooking
{
    // Accounts: login, sign up, change password, staff accounts and deactivation.
    public partial class Controller
    {
        // SHA-256 of the password as 64 upper-case hex characters, the format stored in Account.PasswordHash.
        // Gives the same result as CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', 'password'), 2) in the seed script.
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("X2"));   // each byte becomes 2 upper-case hex characters
                return sb.ToString();
            }
        }

        // One row (AccountID, Username, FullName, Role) if the username and password belong to an ACTIVE account,
        // otherwise null. Only the hash is compared, the password itself is never sent to the database.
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

        // True if an account (of any role) already uses this username.
        public bool UsernameExists(string username)
        {
            string query = "SELECT COUNT(*) FROM Account WHERE Username = @Username;";
            var p = new Dictionary<string, object> { { "@Username", username } };
            object result = dbMan.ExecuteScalar(query, p);
            return result != null && Convert.ToInt32(result) > 0;
        }

        // A customer registers themselves: role CUSTOMER, no creator. Returns 1 on success, 0 on failure.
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
                { "@Phone", phone == "" ? null : phone }   // empty phone is saved as NULL
            };
            return dbMan.ExecuteNonQuery(query, p);
        }

        // Any signed-in user changes their own password. The old password must be right:
        // the WHERE only matches when the old hash is correct, so 1 = changed, 0 = wrong old password.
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

        // An admin creates a clerk or another admin. CreatedByAccountID records which admin made it.
        // (The trigger trg_Account_CheckRoles refuses a creator who is not an admin.) Returns 1 on success, 0 on failure.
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

        // Every clerk and admin, with who created the account, for the staff accounts grid.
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

        // Deactivates a staff account and writes the audit row in one transaction (see sp_DeactivateAccount).
        // Returns 0 if it failed; the reason is shown in a message.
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
