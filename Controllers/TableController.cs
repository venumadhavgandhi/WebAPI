using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;   // or MySqlConnector if you prefer
using System.Data;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TableController : ControllerBase
    {
        private readonly string _connectionString;

        public TableController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: api/Table
        [HttpGet]
        public async Task<IEnumerable<AdcodeRow>> GetAll()
        {
            var list = new List<AdcodeRow>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string sql = "SELECT Adcode_Id, Year, Cleaning_Number, List_Number, Release_Date FROM mrk_adcode";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new AdcodeRow
                {
                    Adcode_Id = reader.GetString("Adcode_Id"),
                    Year = reader.GetInt32("Year"),
                    Cleaning_Number = reader.GetInt32("Cleaning_Number"),
                    List_Number = reader.GetInt32("List_Number"),
                    Release_Date = reader.GetDateTime("Release_Date")
                });
            }

            return list;
        }

        // GET: api/Table/AD001
        [HttpGet("{id}")]
        public async Task<ActionResult<AdcodeRow>> GetById(string id)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string sql = @"SELECT Adcode_Id, Year, Cleaning_Number, List_Number, Release_Date
                           FROM mrk_adcode
                           WHERE Adcode_Id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return NotFound();
            }

            var row = new AdcodeRow
            {
                Adcode_Id = reader.GetString("Adcode_Id"),
                Year = reader.GetInt32("Year"),
                Cleaning_Number = reader.GetInt32("Cleaning_Number"),
                List_Number = reader.GetInt32("List_Number"),
                Release_Date = reader.GetDateTime("Release_Date")
            };

            return Ok(row);
        }

        // DELETE: api/Table/AD001
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteId(string id)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            // DELETE syntax: DELETE FROM table ... (no *)
            string sql = @"DELETE FROM mrk_adcode
                           WHERE Adcode_Id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            // For DELETE use ExecuteNonQuery, not ExecuteReader
            int rowsAffected = await cmd.ExecuteNonQueryAsync(); // MySqlCommand supports this. [web:92][web:100]

            if (rowsAffected == 0)
            {
                return NotFound(); // no record with this id. [web:81][web:88]
            }

            return NoContent(); // 204 if deleted. [web:87]
        }


        [HttpPut("{id}")] // PUT: api/table/AD001
        public async Task<ActionResult> UpdateId(string id, [FromBody] AdcodeRow value)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string sql = @"
                      UPDATE mrk_adcode
                          SET 
                             Year = @Year,
                             Cleaning_Number = @Cleaning_Number,
                             List_Number = @List_Number,
                             Release_Date = @Release_Date
                         WHERE Adcode_Id = @Adcode_Id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Year", value.Year);
            cmd.Parameters.AddWithValue("@Cleaning_Number", value.Cleaning_Number);
            cmd.Parameters.AddWithValue("@List_Number", value.List_Number);
            cmd.Parameters.AddWithValue("@Release_Date", value.Release_Date);
            cmd.Parameters.AddWithValue("@Adcode_Id", id);   // or value.Adcode_Id

            int rowsAffected = await cmd.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
            {
                return NotFound(); // no record with this id
            }

            return NoContent(); // 204 if updated
             }

        [HttpPost] // POST: api/table
        public async Task<ActionResult> Create([FromBody] AdcodeRow value)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string sql = @"
             INSERT INTO mrk_adcode
                      (Adcode_Id, Year, Cleaning_Number, List_Number, Release_Date)
             VALUES
                      (@Adcode_Id, @Year, @Cleaning_Number, @List_Number, @Release_Date);";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Adcode_Id", value.Adcode_Id);
            cmd.Parameters.AddWithValue("@Year", value.Year);
            cmd.Parameters.AddWithValue("@Cleaning_Number", value.Cleaning_Number);
            cmd.Parameters.AddWithValue("@List_Number", value.List_Number);
            cmd.Parameters.AddWithValue("@Release_Date", value.Release_Date);

            int rows = await cmd.ExecuteNonQueryAsync(); // INSERT → ExecuteNonQuery. [web:92][web:130][web:133]

            if (rows == 0)
                return BadRequest("Insert failed.");

            // Returns 201 with Location header pointing to GET-by-id
            return CreatedAtAction(nameof(GetById),
                new { id = value.Adcode_Id },
                value);
        }

    }


}
