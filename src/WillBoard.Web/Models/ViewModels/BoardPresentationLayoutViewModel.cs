using WillBoard.Core.Enums;

namespace WillBoard.Web.Models.ViewModels
{
    public class BoardPresentationLayoutViewModel
    {
        public string Title { get; set; }

        public BoardViewType BoardViewType { get; set; }
        public bool BoardSynchronization { get; set; }

        public BoardPresentationLayoutViewModel()
        {
            Title = string.Empty;

            BoardViewType = BoardViewType.None;
            BoardSynchronization = false;
        }
    }
}
