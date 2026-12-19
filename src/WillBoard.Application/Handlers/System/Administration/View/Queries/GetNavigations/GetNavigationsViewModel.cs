using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetNavigations
{
    public class GetNavigationsViewModel
    {
        public IEnumerable<Navigation> NavigationCollection { get; set; }
    }
}
