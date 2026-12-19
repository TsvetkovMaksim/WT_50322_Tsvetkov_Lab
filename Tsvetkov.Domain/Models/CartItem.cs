using Tsvetkov.Domain.Entities;

namespace Tsvetkov.Domain.Models;

public class CartItem
{
    public Dancer Item { get; set; } = new();
    public int Qty { get; set; }
}
