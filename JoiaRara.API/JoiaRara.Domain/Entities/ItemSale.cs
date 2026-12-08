using JoiaRara.Domain.Exceptions;

namespace JoiaRara.Domain.Entities;

public class ItemSale : Entity
{
    protected ItemSale()
    {
    }

    public ItemSale(Guid id, DateTime creatOn, DateTime modifyOn, decimal unitPrice,
        int quantity, Guid saleId, Guid itemBatchId) : base(id, creatOn, modifyOn)
    {
        if (quantity <= 0)
            throw new DomainException("A quantidade deve ser maior que zero.");

        if (unitPrice < 0)
            throw new DomainException("O preço unitário não pode ser negativo.");

        UnitPrice = unitPrice;
        Quantity = quantity;
        SaleId = saleId;
        ItemBatchId = itemBatchId;
    }

    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal TotalValue => UnitPrice * Quantity;

    // Property Navigation
    public Guid SaleId { get; private set; }
    public Sale Sale { get; private set; } = null!;

    public Guid ItemBatchId { get; private set; }
    public ItemBatch ItemBatch { get; private set; } = null!;
}