using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using WillBoard.Core.Classes;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Services;

namespace WillBoard.Infrastructure.Services.Instance
{
    public class InstanceSynchronizationService : ISynchronizationService
    {
        private readonly ConcurrentDictionary<SynchronizationSubscription, string[]> _synchronizationSubscriptionCollection = new ConcurrentDictionary<SynchronizationSubscription, string[]>();

        private readonly ILogger _logger;
        private readonly IOnlineCounterService _onlineCounterService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public InstanceSynchronizationService(ILogger<InstanceSynchronizationService> logger, IOnlineCounterService onlineCounterService, IDateTimeProvider dateTimeProvider)
        {
            _logger = logger;
            _onlineCounterService = onlineCounterService;
            _dateTimeProvider = dateTimeProvider;

            // Using Thread for long running work instead of Task
            // https://github.com/davidfowl/AspNetCoreDiagnosticScenarios/blob/master/AsyncGuidance.md#avoid-using-taskrun-for-long-running-work-that-blocks-the-thread
            var thread = new Thread(Heartbeat)
            {
                IsBackground = true
            };

            thread.Start();
        }

        private void Heartbeat()
        {
            while (true)
            {
                try
                {
                    foreach (var synchronizationSubscription in _synchronizationSubscriptionCollection)
                    {
                        _onlineCounterService.AddOrUpdate(synchronizationSubscription.Key.IpVersion, synchronizationSubscription.Key.IpNumber);
                    }

                    var online = _onlineCounterService.Count();

                    var presentationSynchronizationMessage = new PresentationSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Heartbeat,
                        Data = new
                        {
                            online = online
                        }
                    };

                    var inspectionSynchronizationMessage = new InspectionSynchronizationMessage()
                    {
                        Event = SynchronizationEvent.Heartbeat,
                        Data = new
                        {
                            online = online
                        }
                    };

                    NotifyAll(presentationSynchronizationMessage);
                    NotifyAll(inspectionSynchronizationMessage);
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Exception occurred during {Method}.", nameof(Heartbeat));
                }

                Thread.Sleep(30_000);
            }
        }

        public void Notify<T>(T synchronizationMessage, params string[] synchronizationNameCollection) where T : class
        {
            if (synchronizationNameCollection is null)
            {
                throw new ArgumentNullException(nameof(synchronizationNameCollection));
            }

            foreach (var synchronizationName in synchronizationNameCollection)
            {
                foreach (var synchronizationSubscription in _synchronizationSubscriptionCollection)
                {
                    if (synchronizationSubscription.Value.Contains(synchronizationName) == true)
                    {
                        NotifySubscription(synchronizationSubscription.Key, synchronizationMessage);
                    }
                }
            }
        }

        private void NotifyAll(object synchronizationMessage)
        {
            foreach (var synchronizationSubscription in _synchronizationSubscriptionCollection)
            {
                NotifySubscription(synchronizationSubscription.Key, synchronizationMessage);
            }
        }

        private void NotifySubscription(SynchronizationSubscription synchronizationSubscription, object synchronizationMessage)
        {
            try
            {
                synchronizationSubscription.Notify(synchronizationMessage);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Exception occurred during {Method}.", nameof(Notify));
            }
        }

        public SynchronizationSubscription<T> Subscribe<T>(IpVersion ipVersion, UInt128 ipNumber, params string[] synchronizationNameCollection) where T : class
        {
            if (synchronizationNameCollection is null)
            {
                throw new ArgumentNullException(nameof(synchronizationNameCollection));
            }

            var subscription = new SynchronizationSubscription<T>(this)
            {
                Id = Guid.NewGuid(),
                Creation = _dateTimeProvider.UtcNow,
                IpVersion = ipVersion,
                IpNumber = ipNumber
            };

            _synchronizationSubscriptionCollection.TryAdd(subscription, synchronizationNameCollection);

            return subscription;
        }

        public void Unsubscribe(SynchronizationSubscription synchronizationSubscription)
        {
            _synchronizationSubscriptionCollection.TryRemove(synchronizationSubscription, out string[] _);
        }
    }
}
