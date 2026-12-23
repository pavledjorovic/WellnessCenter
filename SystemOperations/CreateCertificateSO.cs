using Domain;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations
{
    public class CreateCertificateSO : BaseSO
    {
        private readonly Certificate certificate;

        public CreateCertificateSO(Certificate certificate)
        {
            this.certificate = certificate ?? throw new ArgumentNullException(nameof(certificate));
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Add(certificate);
        }
    }
}
