using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{
    public const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = instagram;
                                            Username = postgres;
                                            Password = 654321";


    public IDbConnection GetDbConnection()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        return connection;
    }
}
