using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassicThread
{
    public class GetClassicThreadViewModel
    {
        public bool Verification { get; set; }
        public Post Thread { get; set; }
        public Post[] ReplyCollection { get; set; }
        public int? Last { get; set; }
    }
}
