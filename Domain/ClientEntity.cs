using Domain.ConcreteEvents;
using Domain.Contracts;
using Domain.CustomExceptions;


namespace Domain
{
    public class ClientEntity
    {
        private ClientEntity() { }

        public Guid ClientId { get; private set; }

        public decimal Balance { get; private set;}

       
        private readonly List<ITransaction> _trans= new List<ITransaction>();
        public List<ITransaction> transactions=> _trans;

        private void ApplyTransaction(ITransaction transaction)
        {
            switch (transaction)
            {
                case CreditTransaction tr:
                    Balance += tr.Amount;
                    break;
                case DebitTransaction tr:
                    if (Balance < tr.Amount)
                    {
                        throw new Exception();
                    }
                    Balance -= tr.Amount;
                    break;
            }
            _trans.Add(transaction);
        }


        //for marten
        public void Apply(CreditTransaction trans)
        {
            ClientId = trans.ClientId;
            Balance += trans.Amount;
            _trans.Add(trans);
        }

        public void Apply(DebitTransaction trans)
        {
            
            if (Balance < trans.Amount)
            {
                throw new InvalidTransactionException("balance < amount");
            }

            ClientId = trans.ClientId;
            Balance -= trans.Amount;
            _trans.Add(trans);
        }


        public ITransaction RevertTransaction(ITransaction trans,bool isMarten=false)
        {
            ITransaction? transactionToRevert = _trans.FirstOrDefault(t => t.Id == trans.Id);
            if (transactionToRevert == null)
            {
                throw new NotFoundException(); ;
            }

            if (transactionToRevert is CreditTransaction && trans.Amount> Balance)
            {
                throw new RevertFailedException();
            }

            ITransaction reverted = transactionToRevert switch
            {
                DebitTransaction dt => new CreditTransaction(Guid.NewGuid(), dt.ClientId, DateTime.UtcNow, dt.Amount),
                CreditTransaction ct => new DebitTransaction(Guid.NewGuid(), ct.ClientId, DateTime.UtcNow, ct.Amount),
                _ => throw new InvalidTransactionException()
            };
            if (isMarten == false)
            {
                ApplyTransaction(reverted);
            }
            return reverted;
        }


        public static ClientEntity Redo(IEnumerable<ITransaction> transactions,Guid clientId)
        {
            ITransaction? tr2 = transactions.FirstOrDefault();
            Guid? clId = tr2?.ClientId;
            if (clId == null || clId.Value != clientId)
            {
                throw new NotFoundException();
            }

            if ((transactions.Any(tr => tr.ClientId != clientId)))
            {
                throw new InvalidTransactionException("client id differs from trans.clientId");
            }

            ClientEntity client = new();
            foreach(var tr in transactions)
            {
                client.ApplyTransaction(tr);
            }
            return client;
        }

        
    }
}
