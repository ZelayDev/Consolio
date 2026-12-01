namespace Consolio
{
    public abstract class Keymap<TAction, PAction> : IKeymap where TAction : struct, Enum where PAction : struct, Enum
    {
        private readonly Dictionary<ConsoleKey, TAction> Map = new();
        private readonly Dictionary<ConsoleKey, PAction> PauseMap = new();

        
        protected ConsoleKey[] BindKeys(ConsoleKey[] Keys, TAction Action)
        {
            return Map.Add(Keys, Action);
        }
        
        protected ConsoleKey[] BindKeys(ConsoleKey[] Keys, PAction Action)
        {
            return PauseMap.Add(Keys, Action);
        }
        
        
        public TAction GetAction(ConsoleKey Key)
        {
            return Map.GetValueOrDefault(Key);
        }
        
        public PAction GetPauseAction(ConsoleKey Key)
        {
            return PauseMap.GetValueOrDefault(Key);
        }
        
        
        public abstract IEnumerable<KeyBinds> GetBinds();
    }
}