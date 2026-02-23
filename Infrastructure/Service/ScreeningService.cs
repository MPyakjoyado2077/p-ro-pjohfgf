using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class ScreeningService : IScreeningService
{private string connectionstring=$@"Host=localhost; Port=5432;Username=postgres;Database=adonethome1; Password=12345";
 
    public void Add(Screening screening)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"INSERT INTO screenings 
                    (movie_id, theater_id, screening_time, ticket_price, available_seats)
                    VALUES (@movieId, @theaterId, @time, @price, @seats)";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@movieId", screening.MovieId);
        cmd.Parameters.AddWithValue("@theaterId", screening.TheaterId);
        cmd.Parameters.AddWithValue("@time", screening.ScreeningTime);
        cmd.Parameters.AddWithValue("@price", screening.TicketPrice);
        cmd.Parameters.AddWithValue("@seats", screening.AvailableSeats);

        cmd.ExecuteNonQuery();
    }

    public IEnumerable<Screening> GetAll()
    {
        var list = new List<Screening>();

        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM screenings", connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5)
            });
        }

        return list;
    }

    public Screening? GetById(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM screenings WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5)
            };
        }

        return null;
    }

    public void Update(Screening screening)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"UPDATE screenings SET 
                    movie_id=@movieId,
                    theater_id=@theaterId,
                    screening_time=@time,
                    ticket_price=@price,
                    available_seats=@seats
                    WHERE id=@id";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", screening.Id);
        cmd.Parameters.AddWithValue("@movieId", screening.MovieId);
        cmd.Parameters.AddWithValue("@theaterId", screening.TheaterId);
        cmd.Parameters.AddWithValue("@time", screening.ScreeningTime);
        cmd.Parameters.AddWithValue("@price", screening.TicketPrice);
        cmd.Parameters.AddWithValue("@seats", screening.AvailableSeats);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("DELETE FROM screenings WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void DecreaseAvailableSeats(int screeningId)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"UPDATE screenings 
                    SET available_seats = available_seats - 1
                    WHERE id=@id AND available_seats > 0";using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", screeningId);
        cmd.ExecuteNonQuery();
    }
}