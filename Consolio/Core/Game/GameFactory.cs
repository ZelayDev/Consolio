namespace Consolio
{
    public readonly record struct GameFactory(string Name, Func<Session, DynamicGame> Factory);
}