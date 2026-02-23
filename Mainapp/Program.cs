﻿using System.Runtime.InteropServices;
using Npgsql;
 const string connectionst = @"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=task12;
                                            Password=abdubasirlegen";


// task1
// var connection = new NpgsqlConnection(connectionst);
// connection.Open();

// var cmd = @"select * from movies
//                 where duration = (
//                 select max(duration) from movies
//                 )";

// var command = new NpgsqlCommand(cmd,connection);

// var reader = command.ExecuteReader();

// while (reader.Read())
// {
//     int id = reader.GetInt32(0);
//     var title = reader.GetString(1);
//     var duration = reader.GetInt32(4);
//     System.Console.WriteLine($"{id}\t{title}\t{duration}");
// }


// task2

// var connection = new NpgsqlConnection(connectionst);
// connection.Open();

// var cmd = @"SELECT *
// FROM movies m
// JOIN  screenings s ON m.Id = s.movie_id
// GROUP BY m.title
// HAVING COUNT(DISTINCT s.theater_id) > 1;";

// var command = new NpgsqlCommand(cmd, connection);

// var reader = command.ExecuteReader();

// while (reader.Read())
// {
//     var id = reader.GetInt32(0);
//     var title = reader.GetString(1);
//     System.Console.WriteLine($"{id}\t{title}");
// }

// task3

// var connection = new NpgsqlConnection(connectionst);
// connection.Open();

// var cmd = @"select * from theaters
//             where duration > 5";

// var command = new NpgsqlCommand(cmd , connection);

// var reader = command.ExecuteReader();
// while (reader.Read())
// {
//     var id = reader.GetInt32(0);
//     var name = reader.GetString(1);
//     System.Console.WriteLine($"{id}\t{name}");
// }


//task 4
// var connection = new NpgsqlConnection(connectionst);
// connection.Open();

// var cmd = @"SELECT m.title  ,
//        SUM(t.price)
// FROM movies m
// JOIN tickets t ON m.id = t.movie_id
// GROUP BY m.title
// ORDER BY m.title;";

// var command = new NpgsqlCommand(cmd , connection);


// var reader = command.ExecuteReader();
// while (reader.Read())
// {
//     var id = reader.GetInt32(0);
//     var dec = reader.GetDecimal(1);
//     System.Console.WriteLine(id + " " + dec);
// }


// Task5
// var connection = new NpgsqlConnection(connectionst);
// connection.Open();
// string query = @"
// SELECT t.name, AVG(s.price)
// FROM screenings s
// JOIN theaters t ON s.theater_id = t.id
// GROUP BY t.name
// ORDER BY t.name;";

// using var cmd = new NpgsqlCommand(query, connection);
// using var reader = cmd.ExecuteReader();

// while (reader.Read())
// {
//     Console.WriteLine($"{reader.GetString(0)} {reader.GetDecimal(1)}");
// }

// Task6
// var connection = new NpgsqlConnection(connectionst);
// connection.Open();
// string query = @"
// SELECT s.id, m.title, COUNT(t.id)
// FROM screenings s
// LEFT JOIN tickets t ON s.id = t.screening_id
// JOIN movies m ON s.movie_id = m.id
// GROUP BY s.id, m.title
// ORDER BY s.id;";

// using var cmd = new NpgsqlCommand(query, connection);
// using var reader = cmd.ExecuteReader();

// while (reader.Read())
// {
//     Console.WriteLine($"{reader.GetInt32(0)} {reader.GetString(1)} {reader.GetInt32(2)}");
// }

// Task7

// var connection = new NpgsqlConnection(connectionst);
// connection.Open();
// string query = @"
// SELECT t.name, AVG(s.price)
// FROM screenings s
// JOIN theaters t ON s.theater_id = t.id
// GROUP BY t.name
// ORDER BY t.name;";

// using var cmd = new NpgsqlCommand(query, connection);
// using var reader = cmd.ExecuteReader();

// while (reader.Read())
// {
//     Console.WriteLine($"{reader.GetString(0)} {reader.GetDecimal(1)}");
// }

// Task 8

// var connection = new NpgsqlConnection(connectionst);
// connection.Open();

// string query = @"
// SELECT title, duration
// FROM movies
// WHERE duration > (SELECT AVG(duration) FROM movies)
// ORDER BY title;";

// using var cmd = new NpgsqlCommand(query, connection);
// using var reader = cmd.ExecuteReader();

// while (reader.Read())
// {
//     Console.WriteLine($"{reader.GetString(0)} {reader.GetInt32(1)}");
// }