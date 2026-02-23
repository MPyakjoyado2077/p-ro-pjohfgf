using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class TheaterService : ITheaterService
{private string connectionstring=$@"Host=localhost; Port=5432;Username=postgres;Database=adonethome1; Password=12345";
 
    public void Add(Theater theater)
    {
        using var connection =new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"INSERT INTO theaters 
                    (name, location, manager, phone, capacity)
                    VALUES (@name, @location, @manager, @phone, @capacity)";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@name", theater.Name);
        cmd.Parameters.AddWithValue("@location", (object?)theater.Location ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@manager", (object?)theater.Manager ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)theater.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@capacity", theater.Capacity);

        cmd.ExecuteNonQuery();
    }

    public IEnumerable<Theater> GetAll()
    {
        var theaters = new List<Theater>();

        using var connection =new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM theaters", connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            theaters.Add(new Theater
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.IsDBNull(2) ? null : reader.GetString(2),
                Manager = reader.IsDBNull(3) ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                Capacity = reader.GetInt32(5)
            });
        }

        return theaters;
    }

    public Theater? GetById(int id)
    {
        using var connection =new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM theaters WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Theater
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.IsDBNull(2) ? null : reader.GetString(2),
                Manager = reader.IsDBNull(3) ? null : reader.GetString(3),
                Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
                Capacity = reader.GetInt32(5)
            };
        }

        return null;
    }

    public void Update(Theater theater)
    {
        using var connection =new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"UPDATE theaters SET 
                    name=@name,
                    location=@location,
                    manager=@manager,
                    phone=@phone,
                    capacity=@capacity
                    WHERE id=@id";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", theater.Id);
        cmd.Parameters.AddWithValue("@name", theater.Name);
        cmd.Parameters.AddWithValue("@location", (object?)theater.Location ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@manager", (object?)theater.Manager ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)theater.Phone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@capacity", theater.Capacity);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection =new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("DELETE FROM theaters WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}