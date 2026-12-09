using JoiaRara.Domain.Exceptions;

namespace JoiaRara.Domain.Entities;

public class Payment : Entity
{
   
    protected Payment()
    {
        
    }
    
    public Payment(Guid id, DateTime creatOn, DateTime modifyOn, PaymentMethod paymentMethod, 
        DateTime paymentDate, Guid saleId, decimal amountPaid)
        : base(id, creatOn, modifyOn)
    {
        if (amountPaid <= 0)
            throw new DomainException("O valor do pagamento deve ser maior que zero.");
        
        PaymentMethod = paymentMethod;
        PaymentDate = paymentDate;
        SaleId = saleId;
        AmountPaid = amountPaid;
    }

    public decimal AmountPaid { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public Guid SaleId { get; private set; }
    public Sale Sale { get; private set; }
    
}