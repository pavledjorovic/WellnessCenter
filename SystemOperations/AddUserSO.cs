using DBBroker;
using Domain;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations
{
    public class AddUserSO : BaseSO
    {
        private readonly User u;

        public AddUserSO(User u)
        {
            this.u = u;
        }
        protected override void ExecuteConcreteOperation()
        {
            broker.Add(u);
        }
    }
}
