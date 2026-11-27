
using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

using SqlConnection connection = new SqlConnection(connectionString);

try
{
    connection.Open();

    Console.WriteLine("Connected successfully!");

    string query = "SELECT COUNT(*) FROM Studentet";

    using SqlCommand command = new SqlCommand(query, connection);

    int studentCount = (int)command.ExecuteScalar();

    Console.WriteLine($"Nr i studenteve: {studentCount}");
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

Console.ReadLine();

