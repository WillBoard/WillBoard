using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteNavigation
{
    public class GetDeleteNavigationQueryHandlerRequest : IRequest<Result<GetDeleteNavigationQueryHandlerResponse, InternalError>>
    {
        public Guid NavigationId { get; set; }
    }
}
