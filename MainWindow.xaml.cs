using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TestAppNullComboBox.Models;

namespace TestAppNullComboBox
{
    public sealed partial class MainWindow : Window
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


        private ObservableCollection<FileItem> _files = new();
        public ObservableCollection<FileItem> Files
        {
            get => _files;
            set
            {
                if (_files != value)
                {
                    _files = value ?? new();
                    OnPropertyChanged(nameof(Files));
                }
            }
        }

        private FileItem? _selectedFile;
        public FileItem? SelectedFile
        {
            get => _selectedFile;
            set
            {
                if (_selectedFile != value)
                {
                    _selectedFile = value;
                    OnPropertyChanged(nameof(SelectedFile));
                    OnPropertyChanged(nameof(IsFileSelected));
                }
            }
        }

        public bool IsFileSelected => SelectedFile != null;

        public MainWindow()
        {
            InitializeComponent();
            _ = LoadFilesAsync();
        }

        public async Task LoadFilesAsync()
        {
            var folderPath = "C:/Users";
            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                return;
            }

            var files = await Task.Run(() =>
            {
                return Directory
                .GetFiles(folderPath)
                    .Select(path => new FileItem
                    {
                        FullPath = path,
                        DisplayName = Path.GetFileNameWithoutExtension(path)                            
                    })
                    .ToList();
            });

            Files ??= new();

            Files.Clear();
            foreach (var item in files)
                Files.Add(item);
            
        }
    }
}
