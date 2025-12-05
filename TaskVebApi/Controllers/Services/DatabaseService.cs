using System.Data;
// using MySqlConnector; // Uncomment for MySQL

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // For SQL Server
    public async Task InsertUserAsync(string username, string email)
    {
        const string query = "INSERT INTO Users (Username, Email) VALUES (@username, @email);";

        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
            command.Parameters.Add("@email", SqlDbType.NVarChar, 256).Value = email;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }

    /*
    // For MySQL, use this method instead:
    public async Task InsertUserAsync(string username, string email)
    {
        const string query = "INSERT INTO Users (Username, Email) VALUES (@username, @email);";

        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@email", email);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
    */
}
