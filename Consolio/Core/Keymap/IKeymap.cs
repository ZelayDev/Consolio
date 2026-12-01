namespace Consolio
{
    public interface IKeymap
    {
        public IEnumerable<KeyBinds> GetBinds();
    }
}