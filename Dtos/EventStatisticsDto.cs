namespace завдання2.Dtos
{
    public class EventStatisticsDto
    {
        public int TotalEvents { get; set; }
        public int PublishedCount { get; set; }
        public int CancelledCount { get; set; }
        public int PostponedCount { get; set; }
        public int CompletedCount { get; set; }
        public int UpcomingPublishedCount { get; set; }
        public DateTime? NextUpcomingEventDate { get; set; }
    }
}
