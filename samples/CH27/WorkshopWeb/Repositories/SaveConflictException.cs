namespace WorkshopWeb.Repositories;

// 13.2: a 8.4 ütközése az adatréteg szavaival, hogy a service-nek ne kelljen az EF Core
// kivételét ismernie.
public class SaveConflictException(Exception inner)
    : Exception("A sort közben más is módosította vagy törölte.", inner);
