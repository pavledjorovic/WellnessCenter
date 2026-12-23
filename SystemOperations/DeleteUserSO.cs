using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace SystemOperations
{
    public class DeleteUserSO : BaseSO
    {
        private readonly Domain.User user;
        public Domain.User Result { get; private set; }
        public DeleteUserSO(Domain.User user)
        {
            this.user = user;
        }
        protected override void ExecuteConcreteOperation()
        {
            Result = (User)broker.Delete(user, user.IdUser);
        }
    }
}
