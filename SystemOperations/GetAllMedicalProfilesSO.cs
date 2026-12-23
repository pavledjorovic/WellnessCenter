using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace SystemOperations
{
    public class GetAllMedicalProfilesSO : BaseSO
    {
        public List<MedicalProfile> Result { get; private set; }
        public GetAllMedicalProfilesSO()
        {
        }
        protected override void ExecuteConcreteOperation()
        {
            Result = broker.GetAll(new MedicalProfile()).Cast<MedicalProfile>().ToList();
        }
    }
}
