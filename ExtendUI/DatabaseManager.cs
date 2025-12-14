using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExtendUI
{
    internal static class DatabaseManager
    {
        private static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ExtendUIDB;Integrated Security=True";

        public static void InitializeDatabase()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='UserElements' AND xtype='U')
                        CREATE TABLE UserElements (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Name NVARCHAR(100),
                            PositionX INT,
                            PositionY INT,
                            Width INT,
                            Height INT,
                            Content NVARCHAR(MAX),
                            CreatedDate DATETIME DEFAULT GETDATE()
                        )";

                    using (var command = new SqlCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации БД: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int SaveElement(UserInput element)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO UserElements (Name, PositionX, PositionY, Width, Height, Content)
                        VALUES (@Name, @PosX, @PosY, @Width, @Height, @Content);
                        SELECT SCOPE_IDENTITY();";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Name", element.NameElement);
                        command.Parameters.AddWithValue("@PosX", element.Area.X);
                        command.Parameters.AddWithValue("@PosY", element.Area.Y);
                        command.Parameters.AddWithValue("@Width", element.Area.Width);
                        command.Parameters.AddWithValue("@Height", element.Area.Height);
                        command.Parameters.AddWithValue("@Content", element.GetValue()?.ToString() ?? "");

                        int id = Convert.ToInt32(command.ExecuteScalar());
                        return id;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        public static void DeleteElement(int id)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM UserElements WHERE Id = @Id";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static DataTable GetAllElements()
        {
            DataTable table = new DataTable();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM UserElements ORDER BY Id";

                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return table;
        }
    }
}