namespace Consolio
{
    public readonly record struct KeymapView(IKeymap Keymap, RGBColor IconColor, RGBColor LeaderDotsColor, RGBColor KeysColor, bool UseIcons)
    {
        public string GetIcon(KeyBinds Binds)
        {
            return UseIcons ? Binds.Icon : Binds.Action;
        }
    }
}