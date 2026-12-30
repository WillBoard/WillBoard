using System.Collections.Generic;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBoards
{
    public class GetBoardsViewModel
    {
        public IEnumerable<WillBoard.Core.Entities.Board> BoardCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
