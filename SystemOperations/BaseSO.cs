using DBBroker;

namespace SystemOperations
{
    public abstract class BaseSO
    {
        protected Broker broker;

        public BaseSO()
        {
            broker = new Broker();
        }
        public void ExecuteOperation() // sablonska metoda (Template Method): poziva konkretan korak iz podklase
        {
            try
            {
                broker.OpenConnection();
                broker.BeginTransaction();

                ExecuteConcreteOperation();

                broker.Commit();
            }
            catch
            {
                broker.Rollback();
                throw;
            }
            finally
            {
                broker.CloseConnection();
            }
        }

        protected abstract void ExecuteConcreteOperation();
    }
}

