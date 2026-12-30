namespace Consolio
{
    public static class SpanExtensions
    {
        extension<T>(Span<T> Span)
        {
            public void Shuffle(Random Random)
            {
                for (var i = 0; i < Span.Length; i++)
                {
                    var Position = Random.Next(Span.Length - i + 1);
                    (Span[i], Span[Position]) = (Span[Position], Span[i]);
                }
            }
        }
    }
}