namespace завдання2.Data
{
    // Секція "MongoDb" з appsettings.json / User Secrets
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = "tickets";
    }
}
