namespace Telhai.CS.CsharpCourse._05_WpfLinq.Models
{
    class Song
    {
        public string Id { get; set; }      // GUID string
        public string Artist { get; set; }
        public string Title { get; set; }
        public double Duration { get; set; } // minutes

        public override string ToString()
        {
            // Target format: Title | Artist | X min (Id: ...)
            return string.Format("{0} | {1} | {2:0.#} min (Id: {3})",
                Title, Artist, Duration, Id);
        }
    }
}
