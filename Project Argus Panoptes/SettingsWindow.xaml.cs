using Project_Argus;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Project_Argus
{
    public partial class SettingsWindow : Window
    {
        private readonly string _settingsFile = "settings.json";

        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var settings = new PingSettings
            {
                AlphaIP = AlphaIP.Text,
                BravoIP = BravoIP.Text,
                CharlieIP = CharlieIP.Text,
                AlphaName = AlphaName.Text,
                BravoName = BravoName.Text,
                CharlieName = CharlieName.Text
            };

            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsFile, json);
            MessageBox.Show("Settings saved.");
        }
    }
}
