using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using WillBoard.Core.Enums;
using WillBoard.Core.Interfaces.Caches;
using WillBoard.Core.Managers;

namespace WillBoard.Web.Services
{
    public class BoardAccessService
    {
        private readonly IpManager _ipManager;
        private readonly BoardManager _boardManager;
        private readonly IBoardCache _boardCache;

        public BoardAccessService(IpManager ipManager, BoardManager boardManager, IBoardCache boardCache)
        {
            _ipManager = ipManager;
            _boardManager = boardManager;
            _boardCache = boardCache;
        }

        public async Task<BoardAccess> CheckAsync(HttpContext httpContext)
        {
            var boardId = httpContext.Request.RouteValues["boardId"] as string;
            if (boardId is null)
            {
                return BoardAccess.NotFound;
            }

            var board = await _boardCache.GetAsync(boardId);

            if (board is null || board.Availability == false)
            {
                return BoardAccess.NotFound;
            }

            if (board.Accessibility == BoardAccessibility.Ip)
            {
                var ipVersion = _ipManager.GetIpVersion();
                var ipNumber = _ipManager.GetIpNumber();

                if (ipVersion == IpVersion.None
                    || (ipVersion == IpVersion.IpVersion4 && board.AccessibilityIpVersion4NumberCollection.Any(aipv4n => aipv4n == ipNumber) == false)
                    || (ipVersion == IpVersion.IpVersion6 && board.AccessibilityIpVersion6NumberCollection.Any(aipv6n => aipv6n == ipNumber) == false))
                {
                    return BoardAccess.NotFound;
                }
            }

            _boardManager.SetBoard(board);

            if (board.Accessibility == BoardAccessibility.Password)
            {
                var cookieName = GetPasswordCookieName(board.BoardId);
                var cookiePassword = httpContext.Request.Cookies[cookieName];

                if (board.AccessibilityPassword != cookiePassword)
                {
                    httpContext.Response.Cookies.Delete(cookieName);
                    return BoardAccess.PasswordRequired;
                }
            }

            return BoardAccess.Granted;
        }

        public static string GetPasswordCookieName(string boardId)
        {
            return "password_" + boardId;
        }
    }

    public enum BoardAccess
    {
        Granted = 0,
        NotFound = 1,
        PasswordRequired = 2
    }
}
