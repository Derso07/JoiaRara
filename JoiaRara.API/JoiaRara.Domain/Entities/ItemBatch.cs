using JoiaRara.Domain.Enum;
using JoiaRara.Domain.Exceptions;

namespace JoiaRara.Domain.Entities;

public class ItemBatch : Entity
{
    protected ItemBatch()
    {
    }

    public ItemBatch(Guid id, DateTime createdOn, DateTime modifiedOn,
        int quantity, Guid batchId, Guid jewelId)
        : base(id, createdOn, modifiedOn)
    {
        if (quantity <= 0)
            throw new DomainException("A quantidade do item deve ser maior que zero.");

        Quantity = quantity;
        BatchId = batchId;
        JewelId = jewelId;
        StatusItemJewel = StatusItemJewel.Available; // use o valor do seu enum que significa "disponível"
    }

    public int Quantity { get; private set; }
    public int QuantitySold { get; private set; }
    public int QuantityReturned { get; private set; }
    public StatusItemJewel StatusItemJewel { get; private set; }

    public int Available => Quantity - QuantitySold - QuantityReturned;

    public Guid BatchId { get; private set; }
    public Batch Batch { get; private set; } = null!;

    public Guid JewelId { get; private set; }
    public Jewel Jewel { get; private set; } = null!;

    public void RegisterSale(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("A quantidade vendida deve ser maior que zero.");

        if (quantity > Available)
            throw new DomainException($"Estoque insuficiente. Disponível: {Available}.");

        QuantitySold += quantity;
    }
}