using WillBoard.Core.Entities;
using WillBoard.Core.Enums;

namespace WillBoard.Web.Models.ViewModels
{
    public class ThreadViewModel
    {
        public BoardViewType BoardViewType { get; set; }
        public Post Thread { get; set; }
        public Post[] ReplyCollection { get; set; }
    }
}
