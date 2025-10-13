using System;
using System.IO;

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Media;

using SimpleFileAnalyzer.Core;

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

        private string GetChecksumCompareResults(string computedChecksum, string userInput, string algorithm)
        {
            if (string.IsNullOrEmpty(computedChecksum) || string.IsNullOrEmpty(userInput))
            {
                return "Please provide both checksums for comparison.";
            }

            if (algorithm == "MD5")
            {
                return computedChecksum == userInput ? "Checksums match." : "Checksums do not match.";
            }
            else if (algorithm == "SHA256")
            {
                return computedChecksum == userInput ? "Checksums match." : "Checksums do not match.";
            }
            else if (algorithm == "SHA512")
            {
                return computedChecksum == userInput ? "Checksums match." : "Checksums do not match.";
            }
            else
            {
                return "No valid algorithm specified.";
            }
        }

        private async void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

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
                string filename = Path.GetFileName(selectedFilePath);
                string directory = Path.GetDirectoryName(selectedFilePath) ?? string.Empty;
                string parentDir = Path.GetFileName(directory) ?? string.Empty;

                FileSelectionTextBox.Text = Path.Combine(parentDir, filename);

                fileContent = await File.ReadAllTextAsync(selectedFilePath);
            }

            var md5sum = SimpleChecksums.GetMD5Checksum(fileContent);
            MD5sumTextBox.Text = md5sum;

            var sha256sum = SimpleChecksums.GetSHA256Checksum(fileContent);
            SHA256sumTextBox.Text = sha256sum;

            var sha512sum = SimpleChecksums.GetSHA512Checksum(fileContent);
            SHA512sumTextBox.Text = sha512sum;

            var fileSize = SimpleAnalysis.GetFileSize(selectedFilePath);
            FileSizeTextBlock.Text = fileSize.ToString() + " bytes";

            var lineCount = SimpleAnalysis.GetLineCount(selectedFilePath);
            LineCountTextBlock.Text = lineCount.ToString();

            var charsetInfo = SimpleAnalysis.GetCharset(selectedFilePath);
            EncodingTextBlock.Text = charsetInfo[0];
            ConfidenceTextBlock.Text = charsetInfo[1];

            var headLines = SimpleAnalysis.GetFileHead(selectedFilePath, 10);
            FileHeadTextBox.Text = string.Join(Environment.NewLine, headLines);

            var tailLines = SimpleAnalysis.GetFileTail(selectedFilePath, 10);
            FileTailTextBox.Text = string.Join(Environment.NewLine, tailLines);
        }

        private void CompareMD5sumButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement MD5 comparison logic here
            if (string.IsNullOrEmpty(MD5sumTextBox.Text) || string.IsNullOrEmpty(MD5sumUserInput.Text))
            {
                MD5sumComparisonResultTextBlock.Text = "Please provide both MD5 checksums for comparison.";
                return;
            }

            string results = GetChecksumCompareResults(MD5sumTextBox.Text, MD5sumUserInput.Text, "MD5");

            if (results == "Checksums match.")
            {
                // Checksums match
                if (MD5sumComparisonResultTextBlock != null)
                {
                    MD5sumComparisonResultTextBlock.Text = results;
                    MD5sumComparisonResultTextBlock.Foreground = Brushes.Green;
                }
            }
            else
            {
                MD5sumComparisonResultTextBlock.Text = results;
                MD5sumComparisonResultTextBlock.Foreground = Brushes.Red;
            }
        }

        private void CompareSHA256sumButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement SHA256 comparison logic here
            if (string.IsNullOrEmpty(SHA256sumTextBox.Text) || string.IsNullOrEmpty(SHA256sumUserInput.Text))
            {
                SHA256sumComparisonResultTextBlock.Text = "Please provide both SHA256 checksums for comparison.";
                return;
            }

            string results = GetChecksumCompareResults(SHA256sumTextBox.Text, SHA256sumUserInput.Text, "SHA256");

            if (results == "Checksums match.")
            {
                // Checksums match
                if (SHA256sumComparisonResultTextBlock != null)
                {
                    SHA256sumComparisonResultTextBlock.Text = results;
                    SHA256sumComparisonResultTextBlock.Foreground = Brushes.Green;
                }
            }
            else
            {
                SHA256sumComparisonResultTextBlock.Text = results;
                SHA256sumComparisonResultTextBlock.Foreground = Brushes.Red;
            }
        }

        private void CompareSHA512sumButton_Click(object sender, RoutedEventArgs e)
        {
            // Implement SHA512 comparison logic here
            if (string.IsNullOrEmpty(SHA512sumTextBox.Text) || string.IsNullOrEmpty(SHA512sumUserInput.Text))
            {
                SHA512sumComparisonResultTextBlock.Text = "Please provide both SHA512 checksums for comparison.";
                return;
            }

            string results = GetChecksumCompareResults(SHA512sumTextBox.Text, SHA512sumUserInput.Text, "SHA512");

            if (results == "Checksums match.")
            {
                // Checksums match
                if (SHA512sumComparisonResultTextBlock != null)
                {
                    SHA512sumComparisonResultTextBlock.Text = results;
                    SHA512sumComparisonResultTextBlock.Foreground = Brushes.Green;
                }
            }
            else
            {
                SHA512sumComparisonResultTextBlock.Text = results;
                SHA512sumComparisonResultTextBlock.Foreground = Brushes.Red;
            }
        }

        private async void ExportLogButton_Click(object sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            string logContent = "";

            string[] sectionHeaders = ["Single File Analysis", "Section 1: Filename", "Section 2: MD5 Checksum", "Section 3: SHA256 Checksum", "Section 4: SHA512 Checksum", "Section 5: Misc File Stats", "Section 6: File Head", "Section 7: File Tail"];

            logContent += sectionHeaders[0] + Environment.NewLine + new string('=', sectionHeaders[0].Length) + Environment.NewLine + Environment.NewLine + sectionHeaders[1] + Environment.NewLine + new string('-', sectionHeaders[1].Length) + Environment.NewLine + selectedFilePath + Environment.NewLine + Environment.NewLine + sectionHeaders[2] + Environment.NewLine + new string('-', sectionHeaders[2].Length) + Environment.NewLine + "Generated MD5 Checksum: " + MD5sumTextBox.Text + Environment.NewLine;

            if (!string.IsNullOrEmpty(MD5sumUserInput.Text))
            {
                logContent += "Verification MD5 Checksum: " + MD5sumUserInput.Text + Environment.NewLine;
                logContent += "MD5 Comparison Result: " + GetChecksumCompareResults(MD5sumTextBox.Text ?? string.Empty, MD5sumUserInput.Text, "MD5") + Environment.NewLine;
            }

            logContent += Environment.NewLine + sectionHeaders[3] + Environment.NewLine + new string('-', sectionHeaders[3].Length) + Environment.NewLine + "Generated SHA256 Checksum: " + SHA256sumTextBox.Text + Environment.NewLine;

            if (!string.IsNullOrEmpty(SHA256sumUserInput.Text))
            {
                logContent += "Verification SHA256 Checksum: " + SHA256sumUserInput.Text + Environment.NewLine;
                logContent += "SHA256 Comparison Result: " + GetChecksumCompareResults(SHA256sumTextBox.Text ?? string.Empty, SHA256sumUserInput.Text, "SHA256") + Environment.NewLine;
            }

            logContent += Environment.NewLine + sectionHeaders[4] + Environment.NewLine + new string('-', sectionHeaders[4].Length) + Environment.NewLine + "Generated SHA512 Checksum: " + SHA512sumTextBox.Text + Environment.NewLine;

            if (!string.IsNullOrEmpty(SHA512sumUserInput.Text))
            {
                logContent += "Verification SHA512 Checksum: " + SHA512sumUserInput.Text + Environment.NewLine;
                logContent += "SHA512 Comparison Result: " + GetChecksumCompareResults(SHA512sumTextBox.Text ?? string.Empty, SHA512sumUserInput.Text, "SHA512") + Environment.NewLine;
            }

            logContent += Environment.NewLine + sectionHeaders[5] + Environment.NewLine + new string('-', sectionHeaders[5].Length) + Environment.NewLine + "File Size: " + FileSizeTextBlock.Text + " | " + "Line Count: " + LineCountTextBlock.Text + " | " + "Detected Encoding: " + EncodingTextBlock.Text + " | " + "Detection Confidence: " + ConfidenceTextBlock.Text + Environment.NewLine + Environment.NewLine + sectionHeaders[6] + Environment.NewLine + new string('-', sectionHeaders[6].Length) + Environment.NewLine + FileHeadTextBox.Text + Environment.NewLine + Environment.NewLine + sectionHeaders[7] + Environment.NewLine + new string('-', sectionHeaders[7].Length) + Environment.NewLine + FileTailTextBox.Text;

                        // Instead of assuming Downloads folder, let user choose where to save
            var options = new FilePickerSaveOptions
            {
                Title = "Save Analysis Log",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("Text Files") { Patterns = new[] { "*.txt" } }
                },
                SuggestedFileName = $"SingleFileAnalysisLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            var result = await topLevel.StorageProvider.SaveFilePickerAsync(options);
            if (result != null)
            {
                await File.WriteAllTextAsync(result.Path.LocalPath, logContent);
            }
        }
    }
}