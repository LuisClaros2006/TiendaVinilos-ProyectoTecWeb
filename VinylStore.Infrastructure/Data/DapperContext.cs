using System;
using System.Collections.Generic;
using System.Text;

using System.Data;
using System.Data.Common;
using Dapper;
using VinylStore.Core.Interfaces;

namespace VinylStore.Infrastructure.Data
{
    public class DapperContext : IDapperContext
    {
        private readonly IDbConnectionFactory _connectionFactory;

        private IDbConnection? _ambientConnection;
        private IDbTransaction? _ambientTransaction;

        public DapperContext(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public void SetAmbientConnection(
            IDbConnection connection,
            IDbTransaction? transaction)
        {
            _ambientConnection = connection;
            _ambientTransaction = transaction;
        }

        public void ClearAmbientConnection()
        {
            _ambientConnection = null;
            _ambientTransaction = null;
        }

        private async Task<T> RunAsync<T>(
            Func<IDbConnection, IDbTransaction?, Task<T>> action)
        {
            if (_ambientConnection != null)
            {
                return await action(
                    _ambientConnection,
                    _ambientTransaction);
            }

            using var connection =
                _connectionFactory.CreateConnection();

            if (connection is DbConnection dbConnection)
            {
                await dbConnection.OpenAsync();
            }
            else
            {
                connection.Open();
            }

            return await action(connection, null);
        }

        public Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            return RunAsync(async (connection, transaction) =>
                await connection.QueryAsync<T>(
                    new CommandDefinition(
                        sql,
                        param,
                        transaction,
                        commandType: commandType)));
        }

        public Task<T?> QueryFirstOrDefaultAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            return RunAsync(async (connection, transaction) =>
                await connection.QueryFirstOrDefaultAsync<T>(
                    new CommandDefinition(
                        sql,
                        param,
                        transaction,
                        commandType: commandType)));
        }

        public Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            return RunAsync(async (connection, transaction) =>
                await connection.ExecuteAsync(
                    new CommandDefinition(
                        sql,
                        param,
                        transaction,
                        commandType: commandType)));
        }

        public Task<T> ExecuteScalarAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            return RunAsync(async (connection, transaction) =>
                (await connection.ExecuteScalarAsync<T>(
                    new CommandDefinition(
                        sql,
                        param,
                        transaction,
                        commandType: commandType)))!);
        }
    }
}
