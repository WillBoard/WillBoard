using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Services;

namespace WillBoard.Core.Classes
{
    public abstract class SynchronizationSubscription : IDisposable
    {
        public Guid Id { get; set; }
        public DateTime Creation { get; set; }
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }

        public abstract void Notify(object data);
        public abstract void Dispose();
    }

    public class SynchronizationSubscription<T> : SynchronizationSubscription where T : class
    {
        private readonly ISynchronizationService _synchronizationService;
        private readonly Channel<T> _deliveryChannel;

        public SynchronizationSubscription(ISynchronizationService synchronizationService)
        {
            _synchronizationService = synchronizationService;

            _deliveryChannel = Channel.CreateUnbounded<T>(new UnboundedChannelOptions()
            {
                SingleReader = true
            });
        }

        public override void Notify(object data)
        {
            var genericData = data as T;
            if (genericData is null)
            {
                return;
            }

            _deliveryChannel.Writer.TryWrite(genericData);
        }

        public IAsyncEnumerable<T> ReadAllData(CancellationToken cancellationToken)
        {
            return _deliveryChannel.Reader.ReadAllAsync(cancellationToken);
        }

        public override void Dispose()
        {
            _synchronizationService.Unsubscribe(this);
            _deliveryChannel.Writer.TryComplete();
        }
    }

    public class PresentationSynchronizationMessage
    {
        public SynchronizationEvent Event { get; set; }
        public object Data { get; set; }
    }

    public class InspectionSynchronizationMessage
    {
        public SynchronizationEvent Event { get; set; }
        public object Data { get; set; }
    }
}
