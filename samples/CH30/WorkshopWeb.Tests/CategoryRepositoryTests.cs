using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Tests;

// 13.4: amit a hamis repository nem mutat meg: az SQL-t.
// Ugyanaz a service, valódi repositorykkal és adatbázissal.
public class CategoryRepositoryTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    [Fact]
    public async Task Check_IgnoresCase()
    {
        await using ApplicationDbContext context = database.CreateContext();

        List<FormError> errors = await CreateService(context)
            .CheckAsync(new CategoryFormViewModel { Name = "KERÁMIA" });

        Assert.Single(errors);
    }

    [Fact]
    public async Task Delete_WithTarget_MovesWorkshops()
    {
        int workshopId = await database.AddWorkshopAsync(capacity: 5);
        await using (ApplicationDbContext context = database.CreateContext())
        {
            CategoryService service = CreateService(context);
            Category ceramics = (await service.FindAsync(1))!;
            Assert.Null(await service.DeleteAsync(ceramics, targetId: 2));
        }

        await using ApplicationDbContext check = database.CreateContext();
        Assert.Equal(2, (await check.Workshops.FindAsync(workshopId))!.CategoryId);
        Assert.Null(await check.Categories.FindAsync(1));
    }

    private static CategoryService CreateService(ApplicationDbContext context)
    {
        return new CategoryService(new Repository<Category>(context),
            new Repository<Workshop>(context), new UnitOfWork(context, TestCache.Create()));
    }
}
