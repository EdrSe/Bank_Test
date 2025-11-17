

namespace Domain.Data
{
    public record StoredTransaction(Guid transId, Guid clId, DateTime dateAdded, string transType, string transData)
    {
    }
}
