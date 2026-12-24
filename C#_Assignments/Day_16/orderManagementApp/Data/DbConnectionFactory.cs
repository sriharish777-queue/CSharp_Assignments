using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using orderManagementApp.Models;

namespace orderManagementApp.Data;

public class DbConnectionFactory
{   
    private readonly string _connectionString;

    public  DbConnectionFactory(IConfiguration configuration)
    {
       _connectionString = configuration.GetConnectionString("orderDb")
       ?? throw new InvalidOperationException("Connection string not found."); 
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }


}
