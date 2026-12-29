namespace WorkshopWeb.Data;

// 32.1: a Services mappából került ide, hogy a nyíl befelé mutasson.
// Az adatréteg csak ennyit kér. Hogy sütiből vagy máshonnan jön, nem tudja.
public interface ICurrentUser
{
    string? Id { get; }
}
