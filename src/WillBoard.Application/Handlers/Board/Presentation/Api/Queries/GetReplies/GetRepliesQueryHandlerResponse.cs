using System.Collections.Generic;
using WillBoard.Application.Models.DataModels;

namespace WillBoard.Application.Handlers.Board.Presentation.Api.Queries.GetReplies
{
    public class GetRepliesQueryHandlerResponse
    {
        public IEnumerable<PostDataModel> DataApiModel { get; set; }
    }
}
