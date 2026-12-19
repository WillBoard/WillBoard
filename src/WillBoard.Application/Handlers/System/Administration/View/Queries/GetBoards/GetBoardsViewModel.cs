using System.Collections.Generic;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBoards
{
    public class GetBoardsViewModel
    {
        public IEnumerable<WillBoard.Core.Entities.Board> BoardCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
