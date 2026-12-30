using WillBoard.Core.Enums;

namespace WillBoard.Web.Models.ViewModels
{
    public class FormPostViewModel
    {
        public BoardViewType BoardViewType { get; set; }
        public bool Verification { get; set; }
        public int? ThreadId { get; set; }
    }
}
