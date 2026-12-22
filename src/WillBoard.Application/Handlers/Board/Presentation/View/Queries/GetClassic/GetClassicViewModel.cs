using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassic
{
    public class GetClassicViewModel
    {
        public bool Verification { get; set; }
        public IDictionary<Post, Post[]> PostDictionary { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
