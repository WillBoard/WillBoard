using WillBoard.Core.Enums;

namespace WillBoard.Web.Metadata
{
    public sealed class ApplicationAreaTypeMetadata
    {
        public ApplicationAreaType ApplicationAreaType { get; }

        public ApplicationAreaTypeMetadata(ApplicationAreaType applicationAreaType)
        {
            ApplicationAreaType = applicationAreaType;
        }
    }
}
