using DecodeLabs_BackendAPI.Models;
using DecodeLabs_BackendAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace DecodeLabs.BackendAPI.Controllers
{
    // RESTful Standard: Route automatic "api/users" banega
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // Database connection string - File ka naam project folder ke andar hi banega
        private readonly string _connectionString = "Data Source=decodelabs.db";

        // Constructor: Jab project run hoga, toh yeh check karega ki Table bani hai ya nahi
        public UsersController()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Email TEXT NOT NULL
                    );";
                command.ExecuteNonQuery();
            }
        }

        // 1. GET Request: Saare users database se fetch karna
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = new List<User>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, Email FROM Users";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2)
                        });
                    }
                }
            }
            return Ok(users); // Status Code: 200 OK
        }

        // 2. POST Request: Naya user database mein secure tarike se insert karna
        [HttpPost]
        public IActionResult CreateUser([FromBody] User newUser)
        {
            // Data Validation Check
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Status Code: 400 Bad Request
            }

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();

                command.CommandText = "INSERT INTO Users (Name, Email) VALUES ($name, $email)";
                command.Parameters.AddWithValue("$name", newUser.Name);
                command.Parameters.AddWithValue("$email", newUser.Email);
                command.ExecuteNonQuery();
            }

            return CreatedAtAction(nameof(GetUsers), newUser); // Status Code: 201 Created
        }

        // 3. DELETE Request: ID ke mutabiq database se user delete karna
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Users WHERE Id = $id";
                command.Parameters.AddWithValue("$id", id);

                int rowsAffected = command.ExecuteNonQuery();

                // Agar wo ID database mein nahi mili
                if (rowsAffected == 0)
                {
                    return NotFound(new { message = $"User with ID {id} not found." }); // Status Code: 404
                }
            }
            return Ok(new { message = $"User with ID {id} deleted successfully from SQLite database." });
        }
    }
}