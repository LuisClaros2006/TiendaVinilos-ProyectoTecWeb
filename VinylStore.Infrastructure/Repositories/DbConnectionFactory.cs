using System;
using System.Collections.Generic;
using System.Text;

using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using VinylStore.Core.Interfaces;

namespace VinylStore.Infrastructure.Repositories
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("ConnectionMySql")
                ?? throw new InvalidOperationException(
                    "No se encontró ConnectionMySql.");
        }

        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
