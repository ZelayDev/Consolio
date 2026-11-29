namespace Consolio
{
    public readonly struct Delay
    {
        public int StartDelay
        {
            get;
            init => field = Math.Max(0, value);
        }

        public int MinDelay
        {
            get;
            init => field = Math.Max(0, value);
        }

        public int ResumeDelay
        {
            get;
            init => field = Math.Max(0, value);
        }


        public int GetDelay(int Value, int Max)
        {
            var Delta = Math.Clamp((float)Value / Max, 0f, 1f);
            return StartDelay + (int)((MinDelay - StartDelay) * Delta);
        }
    }
}