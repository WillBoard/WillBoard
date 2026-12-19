using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCopyThread
{
    public class GetCopyThreadViewModel
    {
        public Post Post { get; set; }
        public IEnumerable<WillBoard.Core.Entities.Board> BoardCollection { get; set; }
    }
}
