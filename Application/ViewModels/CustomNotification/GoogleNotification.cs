using System.Text.Json.Serialization;

namespace Application.ViewModels.CustomNotification;

public class GoogleNotification
{
    public class DataPayload
    {

    }
    public class NotificationPayload : DataPayload
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }
        [JsonPropertyName("body")]
        public string Body { get; set; }
    }

    public class EventPayload : DataPayload
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "event";

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("enName")]
        public string EnName { get; set; }

        [JsonPropertyName("arName")]
        public string ArName { get; set; }
    }
    [JsonPropertyName("priority")]
    public string Priority { get; set; } = "high";

    [JsonPropertyName("to")]
    public string To { get; set; }
    [JsonPropertyName("data")]
    public DataPayload Data { get; set; }

    [JsonPropertyName("notification")]
    public NotificationPayload Notification { get; set; }
}
