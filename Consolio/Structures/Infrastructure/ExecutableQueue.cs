using System.Threading.Channels;

namespace Consolio
{
    public sealed class ExecutableQueue
    {
        private static readonly UnboundedChannelOptions Options = new UnboundedChannelOptions { SingleReader = true };
        
        private readonly Channel<Action> Actions;
        private readonly Channel<Action> PriorityActions;

        private volatile bool _Running;

        public bool Running => _Running;


        public ExecutableQueue()
        {
            Actions = Channel.CreateUnbounded<Action>(Options);
            PriorityActions = Channel.CreateUnbounded<Action>(Options);
        }


        public void Add(Action Action)
        {
            Actions.Writer.TryWrite(Action);
        }

        public void AddPriority(Action Action)
        {
            PriorityActions.Writer.TryWrite(Action);
        }


        public async Task Run(CancellationToken Token)
        {
            _Running = true;

            try
            {
                while (!Token.IsCancellationRequested)
                {
                    while (PriorityActions.Reader.TryRead(out var PriorityAction))
                    {
                        PriorityAction();
                    }

                    if (Actions.Reader.TryRead(out var NormalAction))
                    {
                        NormalAction();
                        continue;
                    }

                    var WaitPriority = PriorityActions.Reader.WaitToReadAsync(Token).AsTask();
                    var WaitNormal   = Actions.Reader.WaitToReadAsync(Token).AsTask();

                    await Task.WhenAny(WaitPriority, WaitNormal);
                }
            }
            catch (OperationCanceledException)
            {

            }
            finally
            {
                _Running = false;
            }
        }
    }
}