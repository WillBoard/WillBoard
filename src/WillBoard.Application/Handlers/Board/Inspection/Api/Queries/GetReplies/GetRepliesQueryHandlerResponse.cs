using System.Collections.Generic;
using WillBoard.Application.Models.DataModels;

namespace WillBoard.Application.Handlers.Board.Inspection.Api.Queries.GetReplies
{
    public class GetRepliesQueryHandlerResponse
    {
        public IEnumerable<PostDataModel> DataApiModelCollection { get; set; }
    }
}
