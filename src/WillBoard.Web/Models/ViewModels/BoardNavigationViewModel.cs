using WillBoard.Core.Enums;

namespace WillBoard.Web.Models.ViewModels
{
    public class BoardNavigationViewModel
    {
        public string Title { get; set; }

        public BoardViewType BoardViewType { get; set; }
        public bool BoardSynchronization { get; set; }

        public BoardNavigationViewModel()
        {
            Title = string.Empty;

            BoardViewType = BoardViewType.None;
            BoardSynchronization = false;
        }
    }
}
