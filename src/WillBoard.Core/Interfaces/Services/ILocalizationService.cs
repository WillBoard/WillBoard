using System.Threading.Tasks;

namespace WillBoard.Core.Interfaces.Services
{
    public interface ILocalizationService
    {
        Task<string> GetLocalizationAsync(string language, string key);
        Task<string> GetLocalizationAsync(string language, string key, params object[] argumentArray);
    }
}
