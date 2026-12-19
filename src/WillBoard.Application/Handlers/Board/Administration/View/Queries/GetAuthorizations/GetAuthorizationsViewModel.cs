using System.Collections.Generic;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetAuthorizations
{
    public class GetAuthorizationsViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IEnumerable<WillBoard.Core.Entities.Authorization> AuthorizationCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
