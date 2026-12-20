namespace Entities
{
    // כל העמודות מלבד המפתח מאפשרות NULL בטבלת Rating
    public partial class Rating
    {
        public int rating_id { get; set; }
        public string? host { get; set; }
        public string? method { get; set; }
        public string? path { get; set; }
        public string? referer { get; set; }
        public string? user_agent { get; set; }
        public DateTime? record_date { get; set; }
    }
}
