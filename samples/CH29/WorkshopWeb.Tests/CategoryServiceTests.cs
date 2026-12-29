using WorkshopWeb.Models;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Tests;

// 13.4: a szabályok gyors tesztjei.
// Adatbázis nélkül: a service nem tudja, hogy listákkal dolgozik.
public class CategoryServiceTests
{
    private readonly Category ceramics = new() { Id = 1, Name = "Kerámia" };
    private readonly Category textile = new() { Id = 2, Name = "Textil" };
    private readonly Workshop pottery = new() { Id = 10, Title = "Korongozás", CategoryId = 1 };
    private readonly FakeRepository<Category> categories;
    private readonly FakeUnitOfWork unitOfWork = new();
    private readonly CategoryService service;

    // Az xUnit minden teszthez új példányt hoz létre ebből az osztályból.
    public CategoryServiceTests()
    {
        categories = new(c => c.Id, ceramics, textile);
        FakeRepository<Workshop> workshops = new(w => w.Id, pottery);
        service = new CategoryService(categories, workshops, unitOfWork);
    }

    [Theory]
    [InlineData("Textil", null, 1)]
    [InlineData("Textil", 1, 1)]
    [InlineData("Textil", 2, 0)]
    [InlineData("Bőr", null, 0)]
    public async Task Check_NameMustBeUnique(string name, int? ownId, int errorCount)
    {
        List<FormError> errors =
            await service.CheckAsync(new CategoryFormViewModel { Name = name }, ownId);

        Assert.Equal(errorCount, errors.Count);
    }

    [Fact]
    public async Task Create_AddsAndSavesOnce()
    {
        await service.CreateAsync(new CategoryFormViewModel { Name = "Bőr" });

        Assert.Contains(categories.Items, c => c.Name == "Bőr");
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_Empty_NeedsNoTarget()
    {
        string? error = await service.DeleteAsync(textile, targetId: null);

        Assert.Null(error);
        Assert.DoesNotContain(textile, categories.Items);
    }

    [Fact]
    public async Task Delete_WithTarget_MovesWorkshops()
    {
        string? error = await service.DeleteAsync(ceramics, targetId: 2);

        Assert.Null(error);
        Assert.Equal(2, pottery.CategoryId);
        Assert.DoesNotContain(ceramics, categories.Items);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(99)]
    public async Task Delete_BadTarget_ChangesNothing(int? targetId)
    {
        string? error = await service.DeleteAsync(ceramics, targetId);

        Assert.NotNull(error);
        Assert.Equal(1, pottery.CategoryId);
        Assert.Contains(ceramics, categories.Items);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_Conflict_ReturnsError()
    {
        unitOfWork.HasConflict = true;

        Assert.NotNull(await service.DeleteAsync(textile, targetId: null));
    }
}
