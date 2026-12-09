using System.Threading.Channels;

namespace Consolio
{
    public sealed class ExecutableQueue
    {
        private static readonly UnboundedChannelOptions Options = new() { SingleReader = true };

        private readonly Channel<AsyncAction> Actions;
        private readonly Channel<AsyncAction> PriorityActions;

        private readonly CancellationToken CancellationToken;
        
        private volatile bool _Running;

        public bool Running => _Running;


        public ExecutableQueue(CancellationToken Token)
        {
            Actions           = Channel.CreateUnbounded<AsyncAction>(Options);
            PriorityActions   = Channel.CreateUnbounded<AsyncAction>(Options);
            CancellationToken = Token;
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
            Task.Run(Run);
        }

        public void AddPriority(AsyncAction Action)
        {
            PriorityActions.Writer.TryWrite(Action);
            Task.Run(Run);
        }


        private async Task Run()
        {
            if (_Running)
            {
                return;
            }
            
            _Running = true;

            try
            {
                var Token = CancellationToken;
                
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