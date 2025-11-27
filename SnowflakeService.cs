using Snowflake.Data.Client;
using System;
using System.Data;

public class SnowflakeService
{
    private readonly SnowflakeConfig _config;

    public SnowflakeService(SnowflakeConfig config)
    {
        _config = config;
    }

    private SnowflakeDbConnection CreateConnection()
    {
        var conn = new SnowflakeDbConnection
        {
            ConnectionString = _config.BuildConnectionString()
        };
        conn.Open();
        return conn;
    }

    public void ExecuteNonQuery(string sql)
    {
        using (var conn = CreateConnection())
        using (IDbCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    public DataTable ExecuteQuery(string sql)
    {
        using (var conn = CreateConnection())
        using (IDbCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;

            using (IDataReader reader = cmd.ExecuteReader())
            {
                var dt = new DataTable();
                dt.Load(reader);
                return dt;
            }
        }
    }

    public void UploadFileToStage(string localFilePath, string stageName)
    {
        using (var conn = CreateConnection())
        using (IDbCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                $"PUT file://{localFilePath} @{stageName} auto_compress=true;";
            cmd.ExecuteNonQuery();
        }
    }
}
