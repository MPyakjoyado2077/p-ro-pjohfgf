using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class TicketService : ITicketService
{private string connectionstring=$@"Host=localhost; Port=5432;Username=postgres;Database=adonethome1; Password=12345";
 
    public void Add(Ticket ticket)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            var insertTicket = @"INSERT INTO tickets 
                                (screening_id, customer_name, seat_number, price)
                                VALUES (@screeningId, @customer, @seat, @price)";

            using var cmd = new NpgsqlCommand(insertTicket, connection);
            cmd.Transaction = transaction;

            cmd.Parameters.AddWithValue("@screeningId", ticket.ScreeningId);
            cmd.Parameters.AddWithValue("@customer", ticket.CustomerName);
            cmd.Parameters.AddWithValue("@seat", (object?)ticket.SeatNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@price", ticket.Price);

            cmd.ExecuteNonQuery();

            var updateSeats = @"UPDATE screenings 
                                SET available_seats = available_seats - 1
                                WHERE id=@id AND available_seats > 0";

            using var cmd2 = new NpgsqlCommand(updateSeats, connection);
            cmd2.Transaction = transaction;
            cmd2.Parameters.AddWithValue("@id", ticket.ScreeningId);

            cmd2.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IEnumerable<Ticket> GetAll()
    {
        var list = new List<Ticket>();

        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM tickets", connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.IsDBNull(3) ? null : reader.GetString(3),
                Price = reader.GetDecimal(4)
            });
        }

        return list;
    }

    public Ticket? GetById(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM tickets WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.IsDBNull(3) ? null : reader.GetString(3),
                Price = reader.GetDecimal(4)
            };
        }

        return null;
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("DELETE FROM tickets WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}