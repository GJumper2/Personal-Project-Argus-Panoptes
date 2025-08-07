using LiveCharts;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Project_Argus
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private PingSettings _settings;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            LoadSettings();
        }

        /// <summary>
        /// Load settings from settings.json into the _settings object.
        /// </summary>
        private void LoadSettings()
        {
            try
            {
                if (File.Exists("settings.json"))
                {
                    string json = File.ReadAllText("settings.json");
                    _settings = JsonSerializer.Deserialize<PingSettings>(json);
                }
                else
                {
                    MessageBox.Show("Settings file not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Initializes the DispatcherTimer that triggers the ping loop.
        /// </summary>
        private void InitializeTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
        }

        /// <summary>
        /// Starts the timer when the Ping button is clicked.
        /// </summary>
        private void pingBtn_Click(object sender, RoutedEventArgs e)
        {
            _timer.Start();
        }

        /// <summary>
        /// Executes every second to ping devices and update the UI.
        /// </summary>
        private async void Timer_Tick(object sender, EventArgs e)
        {
            if (_settings == null) return;

            try
            {
                // Perform pings
                long alphaPingTime = await PingDevice(_settings.AlphaIP);
                long bravoPingTime = await PingDevice(_settings.BravoIP);
                long charliePingTime = await PingDevice(_settings.CharlieIP);

                // Group results into a list for clean iteration
                var pingResults = new List<(string name, Ellipse status, TextBlock resultBlock, long pingTime)>
                {
                    (_settings.AlphaName, status_Alpha, pingResults_Alpha, alphaPingTime),
                    (_settings.BravoName, status_Bravo, pingResults_Bravo, bravoPingTime),
                    (_settings.CharlieName, status_Charlie, pingResults_Charlie, charliePingTime)
                };

                // Update UI for each result
                foreach (var (name, status, resultBlock, pingTime) in pingResults)
                {
                    SetPingResult(status, resultBlock, pingTime, name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during ping: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a ping to the specified IP address and returns the roundtrip time in ms.
        /// </summary>
        private async Task<long> PingDevice(string ip)
        {
            try
            {
                using (var ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(ip, 1000);
                    return reply.Status == IPStatus.Success ? reply.RoundtripTime : -1;
                }
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Updates the UI elements based on ping results.
        /// </summary>
        private void SetPingResult(Ellipse statusIndicator, TextBlock resultBlock, long pingTime, string name)
        {
            if (pingTime == -1)
            {
                statusIndicator.Fill = Brushes.Red;
                resultBlock.Text = $"{name} - Offline";
            }
            else
            {
                statusIndicator.Fill = Brushes.Green;
                resultBlock.Text = $"{name} - Online - {pingTime} ms";
            }
        }

        /// <summary>
        /// Opens the settings window and reloads the settings after it's closed.
        /// </summary>
        private void OpenSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.ShowDialog();
            LoadSettings(); // Reload settings in case the user saved changes
        }
    }
}
