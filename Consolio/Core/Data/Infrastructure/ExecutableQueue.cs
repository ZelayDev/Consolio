using System.Threading.Channels;

namespace Consolio
{
    public sealed class ExecutableQueue
    {
        private static readonly UnboundedChannelOptions Options = new UnboundedChannelOptions { SingleReader = true };
        
        private readonly Channel<AsyncAction> Actions;
        private readonly Channel<AsyncAction> PriorityActions;

        private volatile bool _Running;

        public bool Running => _Running;


        public ExecutableQueue()
        {
            Actions = Channel.CreateUnbounded<AsyncAction>(Options);
            PriorityActions = Channel.CreateUnbounded<AsyncAction>(Options);
        }


        public void Add(Action Action)
        {
            Add(Action.ToAsync());
        }

        public void AddPriority(Action Action)
        {
            AddPriority(Action.ToAsync());
        }
        
        public void Add(AsyncAction Action)
        {
            Actions.Writer.TryWrite(Action);
        }

        public void AddPriority(AsyncAction Action)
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
                        await PriorityAction();
                    }

                    if (Actions.Reader.TryRead(out var NormalAction))
                    {
                        await NormalAction();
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