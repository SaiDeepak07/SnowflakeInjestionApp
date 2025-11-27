public class SnowflakeConfig
{
    public string AccountIdentifier { get; set; } = "fu64713.ap-southeast-1";
    public string User { get; set; } = "SA_SERVICE_USER";
    public string Password { get; set; } = "StrongPasswordHere";
    public string Warehouse { get; set; } = "COMPUTE_WH";
    public string Database { get; set; } = "DEMO_DB";
    public string Schema { get; set; } = "PUBLIC";
    public string Role { get; set; } = "SA_SERVICE_ROLE";

    public string BuildConnectionString()
    {
        return
            $"account={AccountIdentifier};" +
            $"user={User};" +
            $"password={Password};" +
            $"warehouse={Warehouse};" +
            $"db={Database};" +
            $"schema={Schema};" +
            $"role={Role}";
    }
}
