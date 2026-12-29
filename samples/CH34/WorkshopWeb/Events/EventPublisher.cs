namespace WorkshopWeb.Events;

// 34.4: esemény a folyamaton belül: aki küldi, nem tudja, ki figyel rá.
public interface IEventHandler<in TEvent>
{
    Task HandleAsync(TEvent happened);
}

// A küldő nem tudja, ki figyel. A figyelők sorban, a küldő tranzakciójában
// futnak: ha az egyik hibázik, a kiváltó művelet is visszagördül.
public class EventPublisher(IServiceProvider services)
{
    public async Task PublishAsync<TEvent>(TEvent happened)
    {
        foreach (IEventHandler<TEvent> handler in
            services.GetServices<IEventHandler<TEvent>>())
        {
            await handler.HandleAsync(happened);
        }
    }
}
