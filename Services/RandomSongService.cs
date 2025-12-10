using System;
using System.Collections.Generic;
using Telhai.CS.CsharpCourse._05_WpfLinq.Models;

namespace Telhai.CS.CsharpCourse._05_WpfLinq.Services
{
    class RandomSongService : ISongService
    {
        private static readonly RandomSongService _instance = new RandomSongService();
        public static RandomSongService Instance { get { return _instance; } }

        private readonly Random rnd = new Random();

        private readonly string[] artists =
        {
            "Ed Sheeran", "Adele", "Taylor Swift", "Shawn Mendes", "One Direction",
            "Justin Bieber", "Zayn", "Harry Styles", "Coldplay", "Imagine Dragons"
        };

        private readonly string[] titles =
        {
            "Lover", "Intentions", "Blank Space", "Perfect", "Stitches",
            "In My Blood", "Dusk Till Dawn", "Peaches", "Skyline", "Ocean Lights"
        };

        private RandomSongService() { }

        public List<Song> GenerateSongs(int count)
        {
            var list = new List<Song>();

            for (int i = 0; i < count; i++)
            {
                string artist = artists[rnd.Next(artists.Length)];
                string title = titles[rnd.Next(titles.Length)];

                // Requirement in the sheet: 2.0 - 10.0
                double duration = 2.0 + (rnd.NextDouble() * 8.0);
                duration = Math.Round(duration, 1);

                list.Add(new Song
                {
                    Id = Guid.NewGuid().ToString(),
                    Artist = artist,
                    Title = title,
                    Duration = duration
                });
            }

            return list;
        }
    }
}
