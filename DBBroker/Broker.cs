using Domain;
using Microsoft.Data.SqlClient;

namespace DBBroker
{
    public class Broker
    {
        private readonly DbConnection connection;

        public Broker()
        {
            connection = new DbConnection();
        }

        public void OpenConnection() => connection.OpenConnection();
        public void CloseConnection() => connection.CloseConnection();
        public void BeginTransaction() => connection.BeginTransaction();
        public void Commit() => connection.Commit();
        public void Rollback() => connection.Rollback();

        public void Add(AbsEntity entity)
        {
            using SqlCommand cmd = CreateInsertCommand(entity);
            cmd.ExecuteNonQuery();
        }

        // Dodaje red i vraca ID koji je baza dodelila
        public long AddAndReturnId(AbsEntity entity)
        {
            using SqlCommand cmd = CreateInsertCommand(entity);
            cmd.CommandText += "; SELECT SCOPE_IDENTITY();";
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public List<AbsEntity> GetAll(AbsEntity entity)
        {
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {entity.TableName} {entity.JoinKeys()}";
            using SqlDataReader reader = cmd.ExecuteReader();
            return entity.Reader(reader);
        }

        // Uslov sadrzi samo nazive parametara (npr. "Username = @username"), a vrednosti idu odvojeno
        public List<AbsEntity> GetByCondition(AbsEntity entity, string condition, Dictionary<string, object?> parameters)
        {
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {entity.TableName} {entity.JoinKeys()} WHERE {condition}";
            AddParameters(cmd, parameters);
            using SqlDataReader reader = cmd.ExecuteReader();
            return entity.Reader(reader);
        }

        public AbsEntity? Update(AbsEntity entity, long id)
        {
            using SqlCommand cmd = connection.CreateCommand();
            Dictionary<string, object?> columns = entity.GetColumns();
            string set = string.Join(", ", columns.Keys.Select(c => $"{c} = @{c}"));

            cmd.CommandText = $"UPDATE {entity.TableName} SET {set} WHERE {entity.GetIdColumn()} = @id";
            AddParameters(cmd, columns);
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() == 0 ? null : entity;
        }

        public AbsEntity? Delete(AbsEntity entity, long id)
        {
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = $"DELETE FROM {entity.TableName} WHERE {entity.GetIdColumn()} = @id";
            cmd.Parameters.AddWithValue("@id", id);

            return cmd.ExecuteNonQuery() == 0 ? null : entity;
        }

        public void DeleteByCondition(AbsEntity entity, string condition, Dictionary<string, object?> parameters)
        {
            using SqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = $"DELETE FROM {entity.TableName} WHERE {condition}";
            AddParameters(cmd, parameters);
            cmd.ExecuteNonQuery();
        }

        private SqlCommand CreateInsertCommand(AbsEntity entity)
        {
            SqlCommand cmd = connection.CreateCommand();
            Dictionary<string, object?> columns = entity.GetColumns();
            string names = string.Join(", ", columns.Keys);
            string values = string.Join(", ", columns.Keys.Select(c => $"@{c}"));

            cmd.CommandText = $"INSERT INTO {entity.TableName} ({names}) VALUES ({values})";
            AddParameters(cmd, columns);
            return cmd;
        }

        private static void AddParameters(SqlCommand cmd, Dictionary<string, object?> parameters)
        {
            foreach (var (name, value) in parameters)
                cmd.Parameters.AddWithValue($"@{name}", value ?? DBNull.Value);
        }
    }
}
