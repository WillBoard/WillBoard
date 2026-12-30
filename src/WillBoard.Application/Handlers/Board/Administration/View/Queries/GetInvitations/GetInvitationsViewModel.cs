using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetInvitations
{
    public class GetInvitationsViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IEnumerable<Invitation> InvitationCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
