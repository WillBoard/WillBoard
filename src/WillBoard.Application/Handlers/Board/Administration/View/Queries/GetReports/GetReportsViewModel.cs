using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetReports
{
    public class GetReportsViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IDictionary<Report, Post> ReportDictionary { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
