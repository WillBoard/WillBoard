using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateThreadExcessive
{
    public class GetUpdateThreadExcessiveQueryHandlerRequest : IRequest<Result<GetUpdateThreadExcessiveQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
        public DateTime? Excessive { get; set; }
    }
}
