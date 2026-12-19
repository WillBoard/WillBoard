using System.Collections.Generic;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccounts
{
    public class GetAccountsViewModel
    {
        public IEnumerable<WillBoard.Core.Entities.Account> AccountCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
