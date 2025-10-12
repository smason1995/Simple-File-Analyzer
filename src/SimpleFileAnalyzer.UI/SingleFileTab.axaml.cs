using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Dialogs;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace SimpleFileAnalyzer.UI
{
    public partial class SingleFileTab : UserControl
    {
        public string selectedFilePath { get; private set; } = string.Empty;
        public string fileContent { get; private set; } = string.Empty;

        public SingleFileTab()
        {
            InitializeComponent();
        }

        // Example event handler for button clicks
        private async void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            // Add your file selection logic here
            var options = new FilePickerOpenOptions
            {
                Title = "Select a file",
                FileTypeFilter = null,
                AllowMultiple = false
            };

            var fileDialog = await topLevel.StorageProvider.OpenFilePickerAsync(options);
            if (fileDialog != null && fileDialog.Count > 0)
            {
                selectedFilePath = fileDialog[0].Path.LocalPath;
                FileSelectionTextBox.Text = Path.GetFileName(selectedFilePath);

                // Read the file content
                fileContent = await File.ReadAllTextAsync(selectedFilePath);
                Console.WriteLine(fileContent);
            }
        }
    }
}