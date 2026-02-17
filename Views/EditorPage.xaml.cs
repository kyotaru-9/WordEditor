using WordEditor.ViewModels;

namespace WordEditor.Views
{
    [QueryProperty(nameof(DocumentId), "DocumentId")]
    public partial class EditorPage : ContentPage
    {
        private readonly EditorViewModel _viewModel;
        private readonly DocumentListViewModel _listViewModel;
        private bool _isWebViewReady;
        private string _pendingHtml = string.Empty;
        private int? _documentId;

        public int DocumentId
        {
            get => _documentId ?? 0;
            set
            {
                _documentId = value;
                if (value > 0)
                {
                    _ = LoadDocumentAsync(value);
                }
                else
                {
                    _ = _viewModel.NewDocumentAsync();
                }
            }
        }

        public EditorPage(EditorViewModel viewModel, DocumentListViewModel listViewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _listViewModel = listViewModel;
            BindingContext = _viewModel;

            _viewModel.LoadHtmlContent += OnLoadHtmlContent;
            _viewModel.DocumentSaved += OnDocumentSaved;

            LoadEditorAsync();
        }

        private async Task LoadDocumentAsync(int documentId)
        {
            await _viewModel.LoadDocumentAsync(documentId);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.UpdateFormattingStateAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _viewModel.LoadHtmlContent -= OnLoadHtmlContent;
            _viewModel.DocumentSaved -= OnDocumentSaved;
        }

        private async void LoadEditorAsync()
        {
            try
            {
                var htmlStream = await FileSystem.OpenAppPackageFileAsync("editor.html");
                using var reader = new StreamReader(htmlStream);
                var html = await reader.ReadToEndAsync();
                EditorWebView.Source = new HtmlWebViewSource { Html = html };
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", $"Failed to load editor: {ex.Message}", "OK");
            }
        }

        private void OnWebViewNavigated(object? sender, WebNavigatedEventArgs e)
        {
            if (e.Result == WebNavigationResult.Success)
            {
                _isWebViewReady = true;
                _viewModel.SetJavaScriptEvaluator(EvaluateJavaScriptAsync);
                
                if (!string.IsNullOrEmpty(_pendingHtml))
                {
                    _ = EditorWebView.EvaluateJavaScriptAsync($"setHtmlContent('{EscapeJsString(_pendingHtml)}')");
                    _pendingHtml = string.Empty;
                }
            }
        }

        private void OnWebViewNavigating(object? sender, WebNavigatingEventArgs e)
        {
        }

        private async Task<string> EvaluateJavaScriptAsync(string script)
        {
            if (!_isWebViewReady) return string.Empty;
            try
            {
                return await EditorWebView.EvaluateJavaScriptAsync(script) ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private void OnLoadHtmlContent(object? sender, string html)
        {
            if (_isWebViewReady && !string.IsNullOrEmpty(html))
            {
                _ = EditorWebView.EvaluateJavaScriptAsync($"setHtmlContent('{EscapeJsString(html)}')");
            }
            else
            {
                _pendingHtml = html;
            }
        }

        private void OnDocumentSaved(object? sender, EventArgs e)
        {
           MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlertAsync("Saved", "Document saved successfully", "OK");
            });
        }

        private async void OnFileClicked(object? sender, EventArgs e)
        {
            var action = await DisplayActionSheetAsync("File", "Cancel", null, "New Document", "Open Document", "Save");
            switch (action)
            {
                case "New Document":
                    await _viewModel.SaveDocumentAsync();
                    await _viewModel.NewDocumentAsync();
                    break;
                case "Open Document":
                    await _viewModel.SaveDocumentAsync();
                    await Shell.Current.GoToAsync("//documents");
                    break;
                case "Save":
                    await _viewModel.SaveDocumentAsync();
                    break;
            }
        }

        private async void OnShareClicked(object? sender, EventArgs e)
        {
            await DisplayAlertAsync("Share", "Share functionality coming soon!", "OK");
        }

        private async void OnHelpClicked(object? sender, EventArgs e)
        {
            await DisplayAlertAsync("Help", "WordEditor - A Microsoft Word-like editor.\n\nUse the toolbar to format your text.\n\nKeyboard shortcuts:\nCtrl+B - Bold\nCtrl+I - Italic\nCtrl+U - Underline\nCtrl+Z - Undo\nCtrl+Y - Redo", "OK");
        }

        private async void OnNewDocumentClicked(object? sender, EventArgs e)
        {
            await _viewModel.SaveDocumentAsync();
            await _viewModel.NewDocumentAsync();
        }

        private async void OnOpenDocumentClicked(object? sender, EventArgs e)
        {
            await _viewModel.SaveDocumentAsync();
            await Shell.Current.GoToAsync("//documents");
        }

        private async void OnTextColorTapped(object? sender, EventArgs e)
        {
            var colors = new[] { "#000000", "#FF0000", "#00FF00", "#0000FF", "#FFFF00", "#FF00FF", "#00FFFF", "#FFFFFF" };
            var colorNames = new[] { "Black", "Red", "Green", "Blue", "Yellow", "Magenta", "Cyan", "White" };
            var action = await DisplayActionSheetAsync("Text Color", "Cancel", null, colorNames);
            if (action != null && action != "Cancel")
            {
                var index = Array.IndexOf(colorNames, action);
                if (index >= 0)
                {
                    var color = colors[index];
                    _viewModel.SelectedTextColor = color;
                    if (_isWebViewReady)
                    {
                        await EditorWebView.EvaluateJavaScriptAsync($"setTextColor('{color}')");
                    }
                }
            }
        }

        private async void OnHighlightColorTapped(object? sender, EventArgs e)
        {
            var colors = new[] { "#FFFFFF", "#FFFF00", "#00FF00", "#00FFFF", "#FF00FF", "#FF0000", "#0000FF" };
            var colorNames = new[] { "None", "Yellow", "Green", "Cyan", "Magenta", "Red", "Blue" };
            var action = await DisplayActionSheetAsync("Highlight Color", "Cancel", null, colorNames);
            if (action != null && action != "Cancel")
            {
                var index = Array.IndexOf(colorNames, action);
                if (index >= 0)
                {
                    var color = colors[index];
                    _viewModel.SelectedHighlightColor = color;
                    if (_isWebViewReady)
                    {
                        await EditorWebView.EvaluateJavaScriptAsync($"setHighlightColor('{color}')");
                    }
                }
            }
        }

        private static string EscapeJsString(string s)
        {
            return s.Replace("\\", "\\\\")
                    .Replace("'", "\\'")
                    .Replace("\"", "\\\"")
                    .Replace("\n", "\\n")
                    .Replace("\r", "\\r")
                    .Replace("\t", "\\t");
        }
    }
}
