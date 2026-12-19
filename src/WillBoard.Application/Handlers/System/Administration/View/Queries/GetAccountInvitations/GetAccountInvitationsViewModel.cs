using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountInvitations
{
    public class GetAccountInvitationsViewModel
    {
        public WillBoard.Core.Entities.Account Account { get; set; }
        public IEnumerable<Invitation> InvitationCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
