using Application.Filter.Base;

namespace Application.Filter
{
    public class FeedbackFilter : TimeRangeBaseFilter
    {
        public string? Reason { get; set; }
        public int? Id { get; set; }

    }
}
