using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Services;

public class MovieService : IMovieService
{private string connectionstring=$@"Host=localhost; Port=5432;Username=postgres;Database=adonethome1; Password=12345";
    public void Add(Movie movie)
    {
        using var connection = new  NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"INSERT INTO movies 
                    (title, director, year, duration, genre, description)
                    VALUES (@title, @director, @year, @duration, @genre, @description)";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@title", movie.Title);
        cmd.Parameters.AddWithValue("@director", (object?)movie.Director ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@year", movie.Year);
        cmd.Parameters.AddWithValue("@duration", movie.Duration);
        cmd.Parameters.AddWithValue("@genre", (object?)movie.Genre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@description", (object?)movie.Description ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public IEnumerable<Movie> GetAll()
    {
        var movies = new List<Movie>();

        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM movies", connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            movies.Add(new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.IsDBNull(2) ? null : reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
                Genre = reader.IsDBNull(5) ? null : reader.GetString(5),
                Description = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }

        return movies;
    }

    public Movie? GetById(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("SELECT * FROM movies WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.IsDBNull(2) ? null : reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
                Genre = reader.IsDBNull(5) ? null : reader.GetString(5),
                Description = reader.IsDBNull(6) ? null : reader.GetString(6)
            };
        }

        return null;
    }

    public void Update(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @"UPDATE movies SET 
                    title=@title,
                    director=@director,
                    year=@year,
                    duration=@duration,
                    genre=@genre,
                    description=@description
                    WHERE id=@id";

        using var cmd = new NpgsqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", movie.Id);
        cmd.Parameters.AddWithValue("@title", movie.Title);
        cmd.Parameters.AddWithValue("@director", (object?)movie.Director ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@year", movie.Year);
        cmd.Parameters.AddWithValue("@duration", movie.Duration);
        cmd.Parameters.AddWithValue("@genre", (object?)movie.Genre ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@description", (object?)movie.Description ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        using var cmd = new NpgsqlCommand("DELETE FROM movies WHERE id=@id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}