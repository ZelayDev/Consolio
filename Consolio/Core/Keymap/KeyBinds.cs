namespace Consolio
{
    public readonly record struct KeyBinds
    (
        ConsoleKey[] Keys,
        string Icon,
        string Action
    );
}