using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;
using Xunit;

namespace Tsvetkov.Tests;

public class CartTests
{
    [Fact]
    public void RepeatedDancerIncrementsQuantityInsteadOfAddingAnotherRow()
    {
        var cart = new Cart();
        var dancer = new Dancer { Id = 1, Height = 165 };
        cart.AddToCart(dancer); cart.AddToCart(dancer);
        Assert.Single(cart.CartItems);
        Assert.Equal(2, cart.CartItems[1].Qty);
        Assert.Equal(2, cart.Count);
        Assert.Equal(330, cart.TotalHeight);
    }

    [Fact]
    public void RemovingDancerRemovesItsWholeQuantityAndRecalculatesTotal()
    {
        var cart = new Cart();
        var dancer = new Dancer { Id = 1, Height = 165 };
        cart.AddToCart(dancer); cart.AddToCart(dancer);
        cart.AddToCart(new Dancer { Id = 2, Height = 140 });
        Assert.Equal(470, cart.TotalHeight);
        cart.RemoveItems(1);
        Assert.Single(cart.CartItems);
        Assert.Equal(1, cart.Count);
        Assert.Equal(140, cart.TotalHeight);
        cart.RemoveItems(999);
        Assert.Equal(140, cart.TotalHeight);
    }

    [Fact]
    public void ClearResetsItemsCountAndTotal()
    {
        var cart = new Cart();
        cart.AddToCart(new Dancer { Id = 1, Height = 165 });
        cart.ClearAll();
        Assert.Empty(cart.CartItems);
        Assert.Equal(0, cart.Count);
        Assert.Equal(0, cart.TotalHeight);
    }
}
