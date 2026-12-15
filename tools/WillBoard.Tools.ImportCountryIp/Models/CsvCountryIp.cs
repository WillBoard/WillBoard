using CsvHelper;

namespace WillBoard.Tools.ImportCountryIp.Models
{
    [CsvRecord]
    public partial class CsvCountryIp
    {
        [CsvColumn(Index = 0)]
        public string From { get; set; }

        [CsvColumn(Index = 1)]
        public string To { get; set; }

        [CsvColumn(Index = 2)]
        public string Code { get; set; }
    }
}
