using Domain;

namespace SystemOperations
{
    public class SearchUsersSO : BaseSO
    {
        private readonly string? name;
        private readonly int? medicalProfileId;
        public List<User> Result { get; private set; } = new();

        public SearchUsersSO(string? name, int? medicalProfileId)
        {
            this.name = name;
            this.medicalProfileId = medicalProfileId;
        }

        protected override void ExecuteConcreteOperation()
        {
            // Bez kriterijuma pretrage vraca se prazna lista
            if (string.IsNullOrEmpty(name) && !medicalProfileId.HasValue)
                return;

            List<string> conditions = new();
            Dictionary<string, object?> parameters = new();

            if (medicalProfileId.HasValue)
            {
                conditions.Add("[User].MedicalProfileId = @medicalProfileId");
                parameters["medicalProfileId"] = medicalProfileId.Value;
            }
            if (!string.IsNullOrEmpty(name))
            {
                conditions.Add("([User].FirstName LIKE @name OR [User].LastName LIKE @name)");
                parameters["name"] = $"%{name}%";
            }

            Result = broker.GetByCondition(new User(), string.Join(" AND ", conditions), parameters)
                           .Cast<User>()
                           .ToList();
        }
    }
}
