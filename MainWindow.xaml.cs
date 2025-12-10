using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using Telhai.CS.CsharpCourse._05_WpfLinq.Models;
using Telhai.CS.CsharpCourse._05_WpfLinq.Services;

namespace Telhai.CS.CsharpCourse._05_WpfLinq
{
    public partial class MainWindow : Window
    {
        private readonly ISongService songService = RandomSongService.Instance;

        // source list (original)
        private List<Song> masterSongs = new List<Song>();

        // currently displayed list
        private List<Song> currentView = new List<Song>();

        public MainWindow()
        {
            InitializeComponent();
            RefreshView(new List<Song>());
        }

        private void RefreshView(IEnumerable<Song> list)
        {
            currentView = list.ToList();

            songsListBox.Items.Clear();
            foreach (var s in currentView)
                songsListBox.Items.Add(s);

            UpdateStats();
        }

        private void UpdateStats()
        {
            double total = currentView.Sum(s => s.Duration);
            double avg = currentView.Count > 0 ? currentView.Average(s => s.Duration) : 0.0;

            Song longest = currentView.Count > 0
                ? currentView.OrderByDescending(s => s.Duration).First()
                : null;

            txtTotalDuration.Text = total.ToString("0.00", CultureInfo.InvariantCulture) + " min";
            txtAverageLength.Text = avg.ToString("0.00", CultureInfo.InvariantCulture) + " min";

            if (longest == null)
                txtLongestSong.Text = "-";
            else
                txtLongestSong.Text = string.Format("{0} ({1}, {2:0.#} min)",
                    longest.Title, longest.Artist, longest.Duration);
        }

        private bool TryParseDuration(string text, out double duration)
        {
            // accept both dot and comma cultures
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out duration))
                return true;

            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out duration);
        }

        // Load 50 Songs
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            masterSongs = songService.GenerateSongs(50);
            RefreshView(masterSongs);
        }

        // Delete Selected
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = songsListBox.SelectedItem as Song;
            if (selected == null) return;

            masterSongs.RemoveAll(s => s.Id == selected.Id);
            RefreshView(currentView.Where(s => s.Id != selected.Id));
        }

        // Sort Duration ↑
        private void btnSortUp_Click(object sender, RoutedEventArgs e)
        {
            RefreshView(masterSongs.OrderBy(s => s.Duration));
        }

        // Sort Duration ↓
        private void btnSortDown_Click(object sender, RoutedEventArgs e)
        {
            RefreshView(masterSongs.OrderByDescending(s => s.Duration));
        }

        // Short Hits (< 3 min)
        private void btnShortHits_Click(object sender, RoutedEventArgs e)
        {
            RefreshView(masterSongs.Where(s => s.Duration < 3.0).OrderBy(s => s.Title));
        }

        // Group by Artist (MsgBox)
        private void btnGroupByArtist_Click(object sender, RoutedEventArgs e)
        {
            var list = masterSongs.Count > 0 ? masterSongs : currentView;

            if (list.Count == 0)
            {
                MessageBox.Show("No songs to group.", "Group by Artist",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var lines = list
                .GroupBy(s => string.IsNullOrWhiteSpace(s.Artist) ? "Unknown" : s.Artist.Trim())
                .OrderBy(g => g.Key)
                .Select(g => string.Format("{0}: {1} songs", g.Key, g.Count()))
                .ToArray();

            MessageBox.Show(string.Join(Environment.NewLine, lines),
                "Group By Artist", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Add Song
        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string title = (txtAddTitle.Text ?? "").Trim();
            string artist = (txtAddArtist.Text ?? "").Trim();
            string durText = (txtAddDuration.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(artist) ||
                string.IsNullOrWhiteSpace(durText))
            {
                MessageBox.Show("All fields are required.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double duration;
            if (!TryParseDuration(durText, out duration))
            {
                MessageBox.Show("Duration must be a number.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // requirement: 1-10 for user add
            if (duration < 1.0 || duration > 10.0)
            {
                MessageBox.Show("Duration must be between 1 and 10.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var song = new Song
            {
                Id = Guid.NewGuid().ToString(),
                Title = title,
                Artist = artist,
                Duration = Math.Round(duration, 1)
            };

            masterSongs.Add(song);
            RefreshView(masterSongs);

            // clear inputs
            txtAddTitle.Text = "";
            txtAddArtist.Text = "";
            txtAddDuration.Text = "";
        }

        // Search (Artist or Title, case-insensitive)
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string q = (txtSearch.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(q))
            {
                RefreshView(masterSongs);
                return;
            }

            var result = masterSongs.Where(s =>
                (s.Title ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (s.Artist ?? "").IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0
            );

            RefreshView(result);
        }

        // Clear Search
        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            RefreshView(masterSongs);
        }
    }
}
