using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace CurdOperation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IConfiguration _config;

        public UserController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var list = new List<User>();

            try
            {
                

                using (var con = new SqliteConnection(
                    _config.GetConnectionString("DefaultConnection")))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
            SELECT
                Id,
                Name,
                Age,city,State,
                Pincode
            FROM User";

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new User
                            {
                                Id = Convert.ToInt16(reader["Id"]),
                                Name = Convert.ToString(reader["Name"]),
                                Age = Convert.ToInt16(reader["Age"]),
                                city = Convert.ToString(reader["city"]),
                                State = Convert.ToString(reader["State"]),
                                Pincode = Convert.ToString(reader["Pincode"])
                            });
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {

            }
            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            User user = null;

            try
            {
                using (var con = new SqliteConnection(
                    _config.GetConnectionString("DefaultConnection")))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
                SELECT
                    Id,
                    Name,
                    Age,
                    City,
                    State,
                    Pincode
                FROM User
                WHERE Id = @Id";

                    cmd.Parameters.AddWithValue("@Id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                Id = Convert.ToInt16(reader["Id"]),
                                Name = Convert.ToString(reader["Name"]),
                                Age = Convert.ToInt16(reader["Age"]),
                                city = Convert.ToString(reader["City"]),
                                State = Convert.ToString(reader["State"]),
                                Pincode = Convert.ToString(reader["Pincode"])
                            };
                        }
                    }
                }

                if (user == null)
                    return NotFound($"User with Id {id} not found.");

                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                using (var con = new SqliteConnection(
                    _config.GetConnectionString("DefaultConnection")))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
                INSERT INTO User
                (
                    Name,
                    Age,
                    City,
                    State,
                    Pincode
                )
                VALUES
                (
                    @Name,
                    @Age,
                    @City,
                    @State,
                    @Pincode
                );";

                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Age", user.Age);
                    cmd.Parameters.AddWithValue("@City", user.city);
                    cmd.Parameters.AddWithValue("@State", user.State);
                    cmd.Parameters.AddWithValue("@Pincode", user.Pincode);

                    cmd.ExecuteNonQuery();
                }

                return Ok("User created successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User user)
        {
            try
            {
                using (var con = new SqliteConnection(
                    _config.GetConnectionString("DefaultConnection")))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
                UPDATE User
                SET
                    Name = @Name,
                    Age = @Age,
                    City = @City,
                    State = @State,
                    Pincode = @Pincode
                WHERE Id = @Id";

                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Age", user.Age);
                    cmd.Parameters.AddWithValue("@City", user.city);
                    cmd.Parameters.AddWithValue("@State", user.State);
                    cmd.Parameters.AddWithValue("@Pincode", user.Pincode);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                        return NotFound($"User with Id {id} not found.");

                    return Ok("User updated successfully.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                using (var con = new SqliteConnection(
                    _config.GetConnectionString("DefaultConnection")))
                {
                    con.Open();

                    var cmd = con.CreateCommand();
                    cmd.CommandText = @"
                DELETE FROM User
                WHERE Id = @Id";

                    cmd.Parameters.AddWithValue("@Id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                        return NotFound($"User with Id {id} not found.");

                    return Ok("User deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }

    public class User
    {
        public Int16 Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public Int16 Age { get; set; }
        [Required]
        public string city { get; set; }
        [Required]
        public string State { get; set; }
        [Required]
        public string Pincode { get; set; }

    }
}
