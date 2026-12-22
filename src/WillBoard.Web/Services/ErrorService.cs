using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using WillBoard.Core.Constants;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Web.Rendering;

namespace WillBoard.Web.Services
{
    public class ErrorService
    {
        private readonly ILocalizationService _localizationService;
        private readonly IConfigurationCache _configurationCache;
        private readonly BoardManager _boardManager;
        private readonly AccountManager _accountManager;
        private readonly ApiService _apiService;
        private readonly ViewModelManager _viewModelManager;

        public ErrorService(ILocalizationService localizationService, IConfigurationCache configurationCache, BoardManager boardManager, AccountManager accountManager, ApiService apiService, ViewModelManager viewModelManager)
        {
            _localizationService = localizationService;
            _configurationCache = configurationCache;
            _boardManager = boardManager;
            _accountManager = accountManager;
            _apiService = apiService;
            _viewModelManager = viewModelManager;
        }

        public async Task<IResult> SystemPresentationViewErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await SystemPresentationViewErrorAsync(externalError);
        }

        public Task<IResult> SystemPresentationViewErrorAsync(ExternalError externalError)
        {
            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/System/Presentation/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> SystemIdentificationViewErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await SystemIdentificationViewErrorAsync(externalError);
        }

        public Task<IResult> SystemIdentificationViewErrorAsync(ExternalError externalError)
        {
            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/System/Identification/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> SystemAdministrationViewErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await SystemAdministrationViewErrorAsync(externalError);
        }

        public Task<IResult> SystemAdministrationViewErrorAsync(ExternalError externalError)
        {
            var account = _accountManager.GetAccount();
            if (account is null)
            {
                return SystemPresentationViewErrorAsync(externalError);
            }

            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/System/Administration/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> SystemAdministrationApiErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await SystemAdministrationApiErrorAsync(externalError);
        }

        public Task<IResult> SystemAdministrationApiErrorAsync(ExternalError externalError)
        {
            var result = Results.Content(_apiService.SerializeError(externalError), ContentType.ApplicationJson, Encoding.UTF8, externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> BoardPresentationViewErrorAsync(InternalError internalError)
        {
            var language = await GetBoardLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await BoardPresentationViewErrorAsync(externalError);
        }

        public Task<IResult> BoardPresentationViewErrorAsync(ExternalError externalError)
        {
            var board = _boardManager.GetBoard();
            if (board is null)
            {
                return SystemPresentationViewErrorAsync(externalError);
            }

            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/Board/Presentation/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> BoardPresentationApiErrorAsync(InternalError internalError)
        {
            var language = await GetBoardLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await BoardPresentationApiErrorAsync(externalError);
        }

        public Task<IResult> BoardPresentationApiErrorAsync(ExternalError externalError)
        {
            var result = Results.Content(_apiService.SerializeError(externalError), ContentType.ApplicationJson, Encoding.UTF8, externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> BoardAdministrationViewErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await BoardAdministrationViewErrorAsync(externalError);
        }

        public Task<IResult> BoardAdministrationViewErrorAsync(ExternalError externalError)
        {
            var account = _accountManager.GetAccount();

            if (account is null)
            {
                return SystemPresentationViewErrorAsync(externalError);
            }

            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/Board/Administration/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> BoardInspectionViewErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await BoardInspectionViewErrorAsync(externalError);
        }

        public Task<IResult> BoardInspectionViewErrorAsync(ExternalError externalError)
        {
            var board = _boardManager.GetBoard();

            if (board is null)
            {
                return SystemPresentationViewErrorAsync(externalError);
            }

            _viewModelManager.SetPageViewModel(externalError);

            IResult result = new RazorViewResult("/Views/Pages/Board/Inspection/ErrorPage.cshtml", externalError.Status);
            return Task.FromResult(result);
        }

        public async Task<IResult> BoardInspectionApiErrorAsync(InternalError internalError)
        {
            var language = await GetSystemLanguageAsync();
            var externalError = await LocalizeAsync(language, internalError);
            return await BoardInspectionApiErrorAsync(externalError);
        }

        public Task<IResult> BoardInspectionApiErrorAsync(ExternalError externalError)
        {
            var result = Results.Content(_apiService.SerializeError(externalError), ContentType.ApplicationJson, Encoding.UTF8, externalError.Status);
            return Task.FromResult(result);
        }

        public Task<IResult> ViewErrorAsync(ApplicationAreaType applicationAreaType, InternalError internalError)
        {
            return applicationAreaType switch
            {
                ApplicationAreaType.SystemIdentification => SystemIdentificationViewErrorAsync(internalError),
                ApplicationAreaType.SystemAdministration => SystemAdministrationViewErrorAsync(internalError),
                ApplicationAreaType.BoardPresentation => BoardPresentationViewErrorAsync(internalError),
                ApplicationAreaType.BoardAdministration => BoardAdministrationViewErrorAsync(internalError),
                ApplicationAreaType.BoardInspection => BoardInspectionViewErrorAsync(internalError),
                _ => SystemPresentationViewErrorAsync(internalError)
            };
        }

        public Task<IResult> ViewErrorAsync(ApplicationAreaType applicationAreaType, ExternalError externalError)
        {
            return applicationAreaType switch
            {
                ApplicationAreaType.SystemIdentification => SystemIdentificationViewErrorAsync(externalError),
                ApplicationAreaType.SystemAdministration => SystemAdministrationViewErrorAsync(externalError),
                ApplicationAreaType.BoardPresentation => BoardPresentationViewErrorAsync(externalError),
                ApplicationAreaType.BoardAdministration => BoardAdministrationViewErrorAsync(externalError),
                ApplicationAreaType.BoardInspection => BoardInspectionViewErrorAsync(externalError),
                _ => SystemPresentationViewErrorAsync(externalError)
            };
        }

        public Task<IResult> ApiErrorAsync(ApplicationAreaType applicationAreaType, InternalError internalError)
        {
            return applicationAreaType switch
            {
                ApplicationAreaType.SystemAdministration => SystemAdministrationApiErrorAsync(internalError),
                ApplicationAreaType.BoardInspection => BoardInspectionApiErrorAsync(internalError),
                _ => BoardPresentationApiErrorAsync(internalError)
            };
        }

        public Task<IResult> ApiErrorAsync(ApplicationAreaType applicationAreaType, ExternalError externalError)
        {
            return applicationAreaType switch
            {
                ApplicationAreaType.SystemAdministration => SystemAdministrationApiErrorAsync(externalError),
                ApplicationAreaType.BoardInspection => BoardInspectionApiErrorAsync(externalError),
                _ => BoardPresentationApiErrorAsync(externalError)
            };
        }

        private async Task<ExternalError> LocalizeAsync(string language, InternalError internalError)
        {
            var message = await _localizationService.GetLocalizationAsync(language, internalError.Code, internalError.ArgumentArray);
            return new ExternalError(internalError.Status, internalError.Code, message);
        }

        private async Task<string> GetSystemLanguageAsync()
        {
            var configuration = await _configurationCache.GetAsync(ConfigurationKey.SystemLanguage);

            if (configuration is null)
            {
                return null;
            }

            if (configuration.Type != ConfigurationType.String)
            {
                return null;
            }

            var language = configuration.Value as string;

            if (language is null)
            {
                return null;
            }

            return language;
        }

        private async Task<string> GetBoardLanguageAsync()
        {
            var board = _boardManager.GetBoard();

            if (board is null)
            {
                return await GetSystemLanguageAsync();
            }

            return board.Language;
        }
    }
}
