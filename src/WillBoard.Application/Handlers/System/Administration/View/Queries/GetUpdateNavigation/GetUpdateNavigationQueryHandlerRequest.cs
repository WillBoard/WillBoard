using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateNavigation
{
    public class GetUpdateNavigationQueryHandlerRequest : IRequest<Result<GetUpdateNavigationQueryHandlerResponse, InternalError>>
    {
        public Guid NavigationId { get; set; }
    }
}
