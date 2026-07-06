namespace mvcAPI.Models
{
    public class Announcements
    {
        public int AnnouncementId { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public DateTime PublishDate { get; set; }
    }
}
