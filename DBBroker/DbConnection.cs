using Microsoft.Data.SqlClient;
using System.Configuration;

namespace DBBroker
{
    public class DbConnection
    {
        private readonly SqlConnection connection;
        private SqlTransaction? transaction;

        public DbConnection()
        {
            // Konekcioni string se nalazi u ServerApp/App.config
            string connectionString = ConfigurationManager.ConnectionStrings["WellnessCenter"]?.ConnectionString
                ?? throw new InvalidOperationException("Connection string 'WellnessCenter' nije podesen u App.config.");
            connection = new SqlConnection(connectionString);
        }

        public void OpenConnection() => connection.Open();
        public void CloseConnection() => connection.Close();
        public void BeginTransaction() => transaction = connection.BeginTransaction();
        public void Commit() => transaction?.Commit();
        public void Rollback() => transaction?.Rollback();
        public SqlCommand CreateCommand() => new SqlCommand("", connection, transaction);
    }
}
