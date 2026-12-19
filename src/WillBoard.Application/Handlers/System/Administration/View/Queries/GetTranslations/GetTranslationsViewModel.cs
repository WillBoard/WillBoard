using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetTranslations
{
    public class GetTranslationsViewModel
    {
        public IEnumerable<Translation> TranslationCollection { get; set; }
    }
}
