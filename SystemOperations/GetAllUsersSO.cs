using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace SystemOperations
{
    public class GetAllUsersSO : BaseSO
    {
        public List<User> Result { get; private set; }
        public GetAllUsersSO()
        {
        }
        protected override void ExecuteConcreteOperation()
        {
            Result = broker.GetAll(new User()).Cast<User>().ToList();
        }
    }
}
