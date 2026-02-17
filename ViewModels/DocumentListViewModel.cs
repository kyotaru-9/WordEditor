using System.Collections.ObjectModel;
using System.Windows.Input;
using WordEditor.Data;
using WordEditor.Models;

namespace WordEditor.ViewModels
{
    public class DocumentListViewModel : BindableObject
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Document> _documents = new();
        private string _searchText = string.Empty;
        private bool _isLoading;

        public ObservableCollection<Document> Documents
        {
            get => _documents;
            set
            {
                _documents = value;
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    _ = SearchDocumentsAsync();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public ICommand NewDocumentCommand { get; }
        public ICommand OpenDocumentCommand { get; }
        public ICommand DeleteDocumentCommand { get; }
        public ICommand RefreshCommand { get; }

        public event EventHandler<int>? DocumentSelected;
        public event EventHandler? NewDocumentRequested;

        public DocumentListViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            
            NewDocumentCommand = new Command(() => NewDocumentRequested?.Invoke(this, EventArgs.Empty));
            OpenDocumentCommand = new Command<Document>(OpenDocument);
            DeleteDocumentCommand = new Command<Document>(async (doc) => await DeleteDocumentAsync(doc));
            RefreshCommand = new Command(async () => await LoadDocumentsAsync());
        }

        public async Task LoadDocumentsAsync()
        {
            IsLoading = true;
            try
            {
                var documents = await _databaseService.GetDocumentsAsync();
                Documents = new ObservableCollection<Document>(documents);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SearchDocumentsAsync()
        {
            IsLoading = true;
            try
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    var documents = await _databaseService.GetDocumentsAsync();
                    Documents = new ObservableCollection<Document>(documents);
                }
                else
                {
                    var documents = await _databaseService.SearchDocumentsAsync(SearchText);
                    Documents = new ObservableCollection<Document>(documents);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void OpenDocument(Document document)
        {
            if (document != null)
            {
                DocumentSelected?.Invoke(this, document.Id);
            }
        }

        private async Task DeleteDocumentAsync(Document document)
        {
            if (document != null)
            {
                await _databaseService.DeleteDocumentAsync(document);
                Documents.Remove(document);
            }
        }
    }
}
