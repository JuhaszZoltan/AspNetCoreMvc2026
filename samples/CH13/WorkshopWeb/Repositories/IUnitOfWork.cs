namespace WorkshopWeb.Repositories;

// 13.3: egy mentés több repositoryhoz. Menteni csak ezen át lehet.
public interface IUnitOfWork
{
    // Minden repository összegyűlt változása egyetlen tranzakcióban.
    Task SaveAsync();
}
