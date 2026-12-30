using System;
using Microsoft.Extensions.DependencyInjection;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Managers;
using WillBoard.Core.Interfaces.Providers;
using WillBoard.Core.Interfaces.Repositories;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Infrastructure.BackgroundServices;
using WillBoard.Infrastructure.Managers;
using WillBoard.Infrastructure.Providers;
using WillBoard.Infrastructure.Services;
using WillBoard.Infrastructure.Services.FileProcessors;
using WillBoard.Infrastructure.Services.Instance;

namespace WillBoard.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection, IConfigurationService configurationService)
        {
            serviceCollection.AddHttpClient();
            serviceCollection.AddMemoryCache();

            serviceCollection.AddTransient<IDateTimeProvider, DateTimeProvider>();

            switch (configurationService.Configuration.Database.Type)
            {
                case DatabaseType.MySQL:
                    serviceCollection.AddSingleton<ISqlConnectionService, Repositories.MySqlConnectionService>();

                    serviceCollection.AddSingleton<IAccountRepository, Repositories.MySql.AccountRepository>();
                    serviceCollection.AddSingleton<IAuthenticationRepository, Repositories.MySql.AuthenticationRepository>();
                    serviceCollection.AddSingleton<IAuthorizationRepository, Repositories.MySql.AuthorizationRepository>();
                    serviceCollection.AddSingleton<IBadIpRepository, Repositories.MySql.BadIpRepository>();
                    serviceCollection.AddSingleton<IBanAppealRepository, Repositories.MySql.BanAppealRepository>();
                    serviceCollection.AddSingleton<IBanRepository, Repositories.MySql.BanRepository>();
                    serviceCollection.AddSingleton<IBoardRepository, Repositories.MySql.BoardRepository>();
                    serviceCollection.AddSingleton<IConfigurationRepository, Repositories.MySql.ConfigurationRepository>();
                    serviceCollection.AddSingleton<ICountryIpRepository, Repositories.MySql.CountryIpRepository>();
                    serviceCollection.AddSingleton<IInvitationRepository, Repositories.MySql.InvitationRepository>();
                    serviceCollection.AddSingleton<ILogRepository, Repositories.MySql.LogRepository>();
                    serviceCollection.AddSingleton<INavigationRepository, Repositories.MySql.NavigationRepository>();
                    serviceCollection.AddSingleton<IPostRepository, Repositories.MySql.PostRepository>();
                    serviceCollection.AddSingleton<IPostIdentityRepository, Repositories.MySql.PostIdentityRepository>();
                    serviceCollection.AddSingleton<IPostMentionRepository, Repositories.MySql.PostMentionRepository>();
                    serviceCollection.AddSingleton<IReportRepository, Repositories.MySql.ReportRepository>();
                    serviceCollection.AddSingleton<ITranslationRepository, Repositories.MySql.TranslationRepository>();
                    serviceCollection.AddSingleton<IVerificationRepository, Repositories.MySql.VerificationRepository>();
                    break;

                default:
                    throw new NotSupportedException($"""Database type "{configurationService.Configuration.Database.Type}" is not supported.""");
            }

            switch (configurationService.Configuration.Cache.Type)
            {
                case CacheType.Memory:
                    serviceCollection.AddSingleton<ILockManager, MemoryLockManager>();
                    serviceCollection.AddSingleton<ICancellationTokenManager, MemoryCancellationTokenManager>();

                    serviceCollection.AddSingleton<IAccountCache, Infrastructure.Caches.Memory.AccountCache>();
                    serviceCollection.AddSingleton<IAuthenticationCache, Infrastructure.Caches.Memory.AuthenticationCache>();
                    serviceCollection.AddSingleton<IAuthorizationCache, Infrastructure.Caches.Memory.AuthorizationCache>();
                    serviceCollection.AddSingleton<IBadIpCache, Infrastructure.Caches.Memory.BadIpCache>();
                    serviceCollection.AddSingleton<IBanAppealCache, Infrastructure.Caches.Memory.BanAppealCache>();
                    serviceCollection.AddSingleton<IBanCache, Infrastructure.Caches.Memory.BanCache>();
                    serviceCollection.AddSingleton<IBoardCache, Infrastructure.Caches.Memory.BoardCache>();
                    serviceCollection.AddSingleton<IConfigurationCache, Infrastructure.Caches.Memory.ConfigurationCache>();
                    serviceCollection.AddSingleton<ICountryIpCache, Infrastructure.Caches.Memory.CountryIpCache>();
                    serviceCollection.AddSingleton<IInvitationCache, Infrastructure.Caches.Memory.InvitationCache>();
                    serviceCollection.AddSingleton<INavigationCache, Infrastructure.Caches.Memory.NavigationCache>();
                    serviceCollection.AddSingleton<IPostCache, Infrastructure.Caches.Memory.PostCache>();
                    serviceCollection.AddSingleton<IReportCache, Infrastructure.Caches.Memory.ReportCache>();
                    serviceCollection.AddSingleton<ITranslationCache, Infrastructure.Caches.Memory.TranslationCache>();
                    serviceCollection.AddSingleton<IVerificationCache, Infrastructure.Caches.Memory.VerificationCache>();
                    serviceCollection.AddSingleton<IBlockListCache, Infrastructure.Caches.Memory.BlockListCache>();
                    break;

                default:
                    throw new NotSupportedException($"""Cache type "{configurationService.Configuration.Cache.Type}" is not supported.""");
            }

            switch (configurationService.Configuration.Storage.Type)
            {
                case StorageType.Instance:
                    serviceCollection.AddSingleton<IStorageService, InstanceStorageService>();
                    break;

                default:
                    throw new NotSupportedException($"""Storage type "{configurationService.Configuration.Storage.Type}" is not supported.""");
            }

            serviceCollection.AddTransient<IPasswordService, PasswordService>();
            serviceCollection.AddTransient<IAuthenticationTokenService, AuthenticationTokenService>();
            serviceCollection.AddTransient<IFFtoolService, InstanceFFtoolService>();
            serviceCollection.AddSingleton<ISynchronizationService, InstanceSynchronizationService>();
            serviceCollection.AddSingleton<IOnlineCounterService, InstanceOnlineCounterService>();
            serviceCollection.AddSingleton<IClassicCaptchaService, InstanceClassicCaptchaService>();
            serviceCollection.AddTransient<IFileProcessor, ImageFileProcessor>();
            serviceCollection.AddTransient<IFileProcessor, MediaFileProcessor>();
            serviceCollection.AddTransient<IFileProcessor, PlainFileProcessor>();
            serviceCollection.AddTransient<IFileService, FileService>();
            serviceCollection.AddTransient<IPostService, PostService>();
            serviceCollection.AddTransient<IVerificationService, VerificationService>();
            serviceCollection.AddTransient<ILocalizationService, LocalizationService>();
            serviceCollection.AddTransient<IBlockListService, BlockListService>();
            serviceCollection.AddTransient<IIpService, IpService>();
            serviceCollection.AddTransient<IReCaptchaV2Service, ReCaptchaV2Service>();
            serviceCollection.AddTransient<ITurnstileService, TurnstileService>();

            serviceCollection.AddHostedService<ExcessiveBackgroundService>();
            serviceCollection.AddHostedService<AnonymizationBackgroundService>();
            serviceCollection.AddHostedService<ModerationBackgroundService>();

            return serviceCollection;
        }
    }
}
