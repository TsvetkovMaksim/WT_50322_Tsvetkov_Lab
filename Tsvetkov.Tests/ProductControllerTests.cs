using Tsvetkov.Domain.Entities;
using Tsvetkov.Domain.Models;
using Tsvetkov.UI.Controllers;
using Tsvetkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace Tsvetkov.Tests;

public class ProductControllerTests
{
    private readonly ICategoryService categories = Substitute.For<ICategoryService>();
    private readonly IProductService products = Substitute.For<IProductService>();
    private readonly List<Category> categoryList = new()
    {
        new() { Id = 1, Name = "Juniors", NormalizedName = "juniors" },
        new() { Id = 2, Name = "Juveniles", NormalizedName = "juveniles" },
        new() { Id = 3, Name = "Open Class", NormalizedName = "open-class" },
        new() { Id = 4, Name = "Kids", NormalizedName = "kids" }
    };

    public ProductControllerTests()
    {
        categories.GetCategoryListAsync().Returns(Task.FromResult(new ResponseData<List<Category>> { Data = categoryList }));
        products.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>()).Returns(Task.FromResult(
            new ResponseData<ListModel<Dancer>> { Data = new() { Items = new() { new() { Id = 10, Name = "Танцор" } } } }));
    }

    [Fact]
    public async Task IndexPutsCategoriesToViewData()
    {
        var controller = new ProductController(categories, products);
        var view = Assert.IsType<ViewResult>(await controller.Index(null));
        Assert.Same(categoryList, view.ViewData["categories"]);
        Assert.Equal("Все", view.ViewData["currentCategory"]);
        Assert.Single(Assert.IsType<ListModel<Dancer>>(view.Model).Items);
    }

    [Theory]
    [InlineData("juniors", "Juniors")]
    [InlineData("juveniles", "Juveniles")]
    [InlineData("open-class", "Open Class")]
    [InlineData("kids", "Kids")]
    public async Task IndexSetsCorrectCurrentCategory(string normalizedName, string name)
    {
        var controller = new ProductController(categories, products);
        var view = Assert.IsType<ViewResult>(await controller.Index(normalizedName, 2));
        Assert.Equal(name, view.ViewData["currentCategory"]);
        await products.Received(1).GetProductListAsync(normalizedName, 2);
    }

    [Fact]
    public async Task IndexReturnsCategoryErrorAsNotFound()
    {
        categories.GetCategoryListAsync().Returns(Task.FromResult(new ResponseData<List<Category>>
        { Success = false, ErrorMessage = "Ошибка групп" }));
        var controller = new ProductController(categories, products);
        var result = Assert.IsType<NotFoundObjectResult>(await controller.Index(null));
        Assert.Equal("Ошибка групп", result.Value);
        await products.DidNotReceive().GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>());
    }

    [Fact]
    public async Task IndexReturnsProductErrorAsNotFound()
    {
        products.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>()).Returns(Task.FromResult(
            new ResponseData<ListModel<Dancer>> { Success = false, ErrorMessage = "Ошибка построек" }));
        var controller = new ProductController(categories, products);
        var result = Assert.IsType<NotFoundObjectResult>(await controller.Index("juniors"));
        Assert.Equal("Ошибка построек", result.Value);
    }
}
