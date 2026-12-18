using System;
using System.Data.SqlClient;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Data
{
    public class UserRepository
    {
        // Login method
        public User Login(string username, string password,
            out string error)
        {
            error = "";

            string sql = @"SELECT u.UserId, u.FullName,
                           u.Username, u.Email, u.Role,
                           u.Status, s.ShopId, s.ShopName
                           FROM Users u
                           LEFT JOIN Shops s
                           ON s.OwnerId = u.UserId
                           WHERE u.Username = @username
                           AND u.PasswordHash = @hash";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);

                cmd.Parameters.AddWithValue("@hash",
                    PasswordHasher.Hash(password));

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();

                    if (status == "Pending")
                    {
                        error = "Your account is waiting for approval.";
                        return null;
                    }

                    if (status == "Suspended")
                    {
                        error = "Your account has been suspended.";
                        return null;
                    }

                    int id = (int)reader["UserId"];
                    string name = reader["FullName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    if (role == "SuperAdmin")
                    {
                        return new SuperAdmin(
                            id, name, username, email);
                    }

                    if (role == "ShopOwner")
                    {
                        return new ShopOwner(
                            id, name, username, email,
                            (int)reader["ShopId"],
                            reader["ShopName"].ToString());
                    }

                    return new Customer(
                        id, name, username, email);
                }
            }
        }

        // Check existing username
        private static int AdminId()
        {
            SuperAdmin admin = Session.CurrentUser as SuperAdmin;
            if (admin == null) throw new UnauthorizedAccessException("Sign in as a Super Admin.");
            return admin.UserId;
        }

        public System.Data.DataTable GetUsers()
        {
            return DbHelper.ExecuteQuery(@"
                SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone,
                       u.Role, u.Status, s.ShopName, u.CreatedAt
                FROM Users u LEFT JOIN Shops s ON s.OwnerId = u.UserId
                WHERE EXISTS (SELECT 1 FROM Users WHERE UserId = @admin
                              AND Role = 'SuperAdmin' AND Status = 'Active')
                ORDER BY u.UserId", new SqlParameter("@admin", AdminId()));
        }

        public bool ChangeStatus(int id, string newStatus, string oldStatus)
        {
            if (newStatus != "Active" && newStatus != "Suspended")
                throw new ArgumentException("Unknown account status.");
            return DbHelper.ExecuteNonQuery(@"
                UPDATE Users SET Status = @status
                WHERE UserId = @id AND Role IN ('ShopOwner','Customer')
                AND Status = @old AND Status <> @status
                AND EXISTS (SELECT 1 FROM Users WHERE UserId = @admin
                            AND Role = 'SuperAdmin' AND Status = 'Active')",
                new SqlParameter("@admin", AdminId()), new SqlParameter("@id", id),
                new SqlParameter("@old", oldStatus), new SqlParameter("@status", newStatus)) == 1;
        }

        public bool EmailExists(string email)
        {
            return Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new SqlParameter("@email", email))) > 0;
        }

        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new SqlParameter("@username", username));

            return (int)count > 0;
        }

        // Registration method
        public int Register(string fullName, string username,
            string password, string email, string phone,
            string role, string shopName, string location)
        {
            if (role != "Customer" && role != "ShopOwner")
            {
                throw new ArgumentException("Invalid role.");
            }

            string sql = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                INSERT INTO Users
                (FullName, Username, PasswordHash,
                Email, Phone, Role, Status)

                VALUES
                (@name, @username, @hash,
                @email, @phone, @role, @status);

                DECLARE @newId INT = SCOPE_IDENTITY();

                IF @role = 'ShopOwner'
                BEGIN
                    INSERT INTO Shops
                    (OwnerId, ShopName, Location)
                    VALUES
                    (@newId, @shop, @location);
                END

                COMMIT TRANSACTION;

                SELECT @newId;";

            object newId = DbHelper.ExecuteScalar(sql,

                new SqlParameter("@name", fullName),
                new SqlParameter("@username", username),
                new SqlParameter("@hash",
                    PasswordHasher.Hash(password)),

                new SqlParameter("@email", email),
                new SqlParameter("@phone",
                    (object)phone ?? DBNull.Value),

                new SqlParameter("@role", role),
                new SqlParameter("@status",
                    role == "ShopOwner" ? "Pending" : "Active"),

                new SqlParameter("@shop",
                    (object)shopName ?? DBNull.Value),

                new SqlParameter("@location",
                    (object)location ?? DBNull.Value));

            return Convert.ToInt32(newId);
        }
    }
}