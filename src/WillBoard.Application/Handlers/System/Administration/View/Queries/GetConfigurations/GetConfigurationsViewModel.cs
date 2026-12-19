using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetConfigurations
{
    public class GetConfigurationsViewModel
    {
        public IEnumerable<Configuration> ConfigurationCollection { get; set; }
    }
}
