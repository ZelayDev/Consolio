namespace Consolio
{
    public delegate Task AsyncAction();

    public delegate Task AsyncAction<in T>(T Item);
    
    public delegate Task AsyncAction<in T1, in T2>(T1 Item1, T2 Item2);
}