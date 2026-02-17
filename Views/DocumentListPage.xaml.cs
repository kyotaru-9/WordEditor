using WordEditor.ViewModels;

namespace WordEditor.Views
{
    public partial class DocumentListPage : ContentPage
    {
        private readonly DocumentListViewModel _viewModel;

        public DocumentListPage(DocumentListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;

            _viewModel.DocumentSelected += OnDocumentSelected;
            _viewModel.NewDocumentRequested += OnNewDocumentRequested;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadDocumentsAsync();
        }

        private async void OnDocumentSelected(object? sender, int documentId)
        {
            var navigationParameter = new Dictionary<string, object>
            {
                { "DocumentId", documentId }
            };
            await Shell.Current.GoToAsync("//editor", navigationParameter);
        }

        private async void OnNewDocumentRequested(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("editor");
        }
    }
}
