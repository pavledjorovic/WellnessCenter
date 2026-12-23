using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace SystemOperations
{
    public class GetAllServicesSO : BaseSO
    {
        public List<Service> Result { get; private set; }
        public GetAllServicesSO()
        {
        }
        protected override void ExecuteConcreteOperation()
        {
            Result = broker.GetAll(new Service()).Cast<Service>().ToList();
        }
    }
}
