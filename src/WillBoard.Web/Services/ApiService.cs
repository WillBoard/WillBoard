using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using WillBoard.Core.Converters;
using WillBoard.Core.Enums;
using WillBoard.Web.Models.ApiModels;

namespace WillBoard.Web.Services
{
    public class ApiService
    {
        private readonly JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters =
            {
                new DateTimeJsonConverter(),
            }
        };

        public string SerializeData<T>(T data)
        {
            var json = new ResponseApiModel()
            {
                Data = data
            };

            return JsonSerializer.Serialize(json, _jsonSerializerOptions);
        }

        public string SerializeError<T>(T error)
        {
            var json = new ResponseApiModel()
            {
                Error = error
            };

            return JsonSerializer.Serialize(json, _jsonSerializerOptions);
        }

        public string SerializeSynchronizationMessage<T>(SynchronizationEvent synchronizationEvent, T synchronizationData)
        {
            var stringBuilder = new StringBuilder();

            stringBuilder.Append("event:");
            stringBuilder.AppendLine(synchronizationEvent.ToString().ToLowerInvariant());
            stringBuilder.Append("data:");

            var jsonData = JsonSerializer.Serialize(synchronizationData, _jsonSerializerOptions);
            stringBuilder.AppendLine(jsonData);

            stringBuilder.AppendLine();

            return stringBuilder.ToString();
        }
    }
}
