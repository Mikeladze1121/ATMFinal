namespace ATMSimulator.Core.Entities
{
    //სესხის ერთი კონკრეტული მოთხოვნა
    public class LoanRequest
    {
        public int Id { get; }
        public int ClientId { get; }
        public decimal Amount { get; }
        public LoanStatus Status { get; private set; }

        public LoanRequest(int id, int clientId, decimal amount)
        {
            Id = id;
            ClientId = clientId;
            Amount = amount;
            Status = LoanStatus.Pending;
        }

        //საჭირო ისტორიის აღდგენა
        public LoanRequest(int id, int clientId, decimal amount, LoanStatus status)
        {
            Id = id;
            ClientId = clientId;
            Amount = amount;
            Status = status;
        }

        public void Approve()
        {
            Status = LoanStatus.Approved;
        }

        public void Reject()
        {
            Status = LoanStatus.Rejected;
        }
    }
}
