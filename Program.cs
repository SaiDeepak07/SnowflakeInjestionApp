using System;

class Program
{
    static void Main(string[] args)
    {
        var config = new SnowflakeConfig
        {
            AccountIdentifier = "fu64713.ap-southeast-1",
            User = "SA_SERVICE_USER",
            Password = "StrongPasswordHere",
            Warehouse = "COMPUTE_WH",
            Database = "DEMO_DB",
            Schema = "PUBLIC",
            Role = "SA_SERVICE_ROLE"
        };

        var service = new SnowflakeService(config);

        Console.WriteLine("Connecting to Snowflake...");

        try
        {
            var dt = service.ExecuteQuery("SELECT CURRENT_TIMESTAMP;");
            Console.WriteLine("Connection successful.");
            Console.WriteLine("Current Timestamp: " + dt.Rows[0][0]);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection failed: " + ex.Message);
        }

        Console.WriteLine("\nRunning INSERT Test...");
        try
        {
            service.ExecuteNonQuery(
                "CREATE TABLE IF NOT EXISTS TEST_TABLE(ID INT, NAME STRING);"
            );

            service.ExecuteNonQuery(
                "INSERT INTO TEST_TABLE VALUES (1, 'Sample Data');"
            );

            Console.WriteLine("Insert completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Insert failed: " + ex.Message);
        }

        Console.WriteLine("\nReading Data...");
        try
        {
            var data = service.ExecuteQuery("SELECT * FROM TEST_TABLE;");
            foreach (System.Data.DataRow r in data.Rows)
            {
                Console.WriteLine($"{r["ID"]} | {r["NAME"]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Read failed: " + ex.Message);
        }

        Console.WriteLine("\nUploading file to stage...");
        try
        {
            string filePath = @"C:\temp\data.json";
            string stageName = "MY_INTERNAL_STAGE";

            service.UploadFileToStage(filePath, stageName);
            Console.WriteLine("File uploaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("File upload failed: " + ex.Message);
        }

        Console.WriteLine("\nDone.");
    }
}
