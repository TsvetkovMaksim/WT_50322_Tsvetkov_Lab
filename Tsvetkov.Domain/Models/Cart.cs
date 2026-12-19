using Tsvetkov.Domain.Entities;
using System.Text.Json.Serialization;

namespace Tsvetkov.Domain.Models;

public class Cart
{
    public Dictionary<int, CartItem> CartItems { get; set; } = new();

    public virtual void AddToCart(Dancer dancer)
    {
        if (CartItems.TryGetValue(dancer.Id, out var item)) item.Qty++;
        else CartItems.Add(dancer.Id, new CartItem { Item = dancer, Qty = 1 });
    }

    public virtual void RemoveItems(int id) => CartItems.Remove(id);
    public virtual void ClearAll() => CartItems.Clear();

    [JsonIgnore]
    public int Count => CartItems.Sum(pair => pair.Value.Qty);
    [JsonIgnore]
    public int TotalHeight => CartItems.Sum(pair => pair.Value.Item.Height * pair.Value.Qty);
}
