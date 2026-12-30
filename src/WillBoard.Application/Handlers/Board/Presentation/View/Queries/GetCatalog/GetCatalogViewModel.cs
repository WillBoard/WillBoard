using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCatalog
{
    public class GetCatalogViewModel
    {
        public IEnumerable<Post> ThreadCollection { get; set; }
    }
}
