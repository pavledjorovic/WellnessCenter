using Microsoft.Data.SqlClient;

namespace Domain
{
    public abstract class AbsEntity
    {
        public abstract string TableName { get; }

        // Naziv kolone primarnog kljuca
        public abstract string GetIdColumn();

        // Kolone i vrednosti za INSERT i UPDATE. Broker ih salje kao SQL parametre.
        public abstract Dictionary<string, object?> GetColumns();

        public abstract string JoinKeys();
        public abstract List<AbsEntity> Reader(SqlDataReader reader);
    }
}
