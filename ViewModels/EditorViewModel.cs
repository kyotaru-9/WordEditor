using System.Collections.ObjectModel;
using System.Windows.Input;
using WordEditor.Data;
using WordEditor.Models;

namespace WordEditor.ViewModels
{
    public class EditorViewModel : BindableObject
    {
        private readonly DatabaseService _databaseService;
        private Document _currentDocument;
        private string _documentTitle = "Untitled Document";
        private bool _isBold;
        private bool _isItalic;
        private bool _isUnderline;
        private bool _isAlignLeft = true;
        private bool _isAlignCenter;
        private bool _isAlignRight;
        private bool _isAlignJustify;
        private bool _isBulletList;
        private bool _isNumberedList;
        private string _selectedFontFamily = "Calibri";
        private int _selectedFontSize = 12;
        private string _selectedTextColor = "#000000";
        private string _selectedHighlightColor = "#FFFFFF";
        private double _selectedLineSpacing = 1.5;
        private int _selectedParagraphSpacing = 10;
        private CancellationTokenSource? _autoSaveCts;
        private Func<string, Task<string>>? _evaluateJavaScriptAsync;

        public ObservableCollection<string> FontFamilies { get; } = new ObservableCollection<string>
        {
            "Arial", "Calibri", "Cambria", "Comic Sans MS", "Courier New",
            "Georgia", "Impact", "Tahoma", "Times New Roman", "Trebuchet MS", "Verdana"
        };

        public ObservableCollection<int> FontSizes { get; } = new ObservableCollection<int>
        {
            8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72
        };

        public ObservableCollection<double> LineSpacings { get; } = new ObservableCollection<double>
        {
            1.0, 1.15, 1.5, 2.0, 2.5, 3.0
        };

        public ObservableCollection<int> ParagraphSpacings { get; } = new ObservableCollection<int>
        {
            0, 5, 10, 15, 20, 25, 30
        };

        public string DocumentTitle
        {
            get => _documentTitle;
            set
            {
                if (_documentTitle != value)
                {
                    _documentTitle = value;
                    OnPropertyChanged();
                    if (_currentDocument != null)
                    {
                        _currentDocument.Title = value;
                    }
                }
            }
        }

        public bool IsBold
        {
            get => _isBold;
            set { _isBold = value; OnPropertyChanged(); }
        }

        public bool IsItalic
        {
            get => _isItalic;
            set { _isItalic = value; OnPropertyChanged(); }
        }

        public bool IsUnderline
        {
            get => _isUnderline;
            set { _isUnderline = value; OnPropertyChanged(); }
        }

        public bool IsAlignLeft
        {
            get => _isAlignLeft;
            set { _isAlignLeft = value; OnPropertyChanged(); }
        }

        public bool IsAlignCenter
        {
            get => _isAlignCenter;
            set { _isAlignCenter = value; OnPropertyChanged(); }
        }

        public bool IsAlignRight
        {
            get => _isAlignRight;
            set { _isAlignRight = value; OnPropertyChanged(); }
        }

        public bool IsAlignJustify
        {
            get => _isAlignJustify;
            set { _isAlignJustify = value; OnPropertyChanged(); }
        }

        public bool IsBulletList
        {
            get => _isBulletList;
            set { _isBulletList = value; OnPropertyChanged(); }
        }

        public bool IsNumberedList
        {
            get => _isNumberedList;
            set { _isNumberedList = value; OnPropertyChanged(); }
        }

        public string SelectedFontFamily
        {
            get => _selectedFontFamily;
            set
            {
                if (_selectedFontFamily != value)
                {
                    _selectedFontFamily = value;
                    OnPropertyChanged();
                }
            }
        }

        public int SelectedFontSize
        {
            get => _selectedFontSize;
            set
            {
                if (_selectedFontSize != value)
                {
                    _selectedFontSize = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedTextColor
        {
            get => _selectedTextColor;
            set
            {
                if (_selectedTextColor != value)
                {
                    _selectedTextColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedHighlightColor
        {
            get => _selectedHighlightColor;
            set
            {
                if (_selectedHighlightColor != value)
                {
                    _selectedHighlightColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public double SelectedLineSpacing
        {
            get => _selectedLineSpacing;
            set
            {
                if (Math.Abs(_selectedLineSpacing - value) > 0.01)
                {
                    _selectedLineSpacing = value;
                    OnPropertyChanged();
                }
            }
        }

        public int SelectedParagraphSpacing
        {
            get => _selectedParagraphSpacing;
            set
            {
                if (_selectedParagraphSpacing != value)
                {
                    _selectedParagraphSpacing = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand BoldCommand { get; }
        public ICommand ItalicCommand { get; }
        public ICommand UnderlineCommand { get; }
        public ICommand AlignLeftCommand { get; }
        public ICommand AlignCenterCommand { get; }
        public ICommand AlignRightCommand { get; }
        public ICommand AlignJustifyCommand { get; }
        public ICommand BulletListCommand { get; }
        public ICommand NumberedListCommand { get; }
        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand ClearFormattingCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand FontFamilyChangedCommand { get; }
        public ICommand FontSizeChangedCommand { get; }
        public ICommand TextColorChangedCommand { get; }
        public ICommand HighlightColorChangedCommand { get; }
        public ICommand LineSpacingChangedCommand { get; }
        public ICommand ParagraphSpacingChangedCommand { get; }

        public event EventHandler? DocumentSaved;
        public event EventHandler<string>? LoadHtmlContent;

        public EditorViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _currentDocument = new Document();

            BoldCommand = new Command(async () => await ExecuteFormatCommand("bold"));
            ItalicCommand = new Command(async () => await ExecuteFormatCommand("italic"));
            UnderlineCommand = new Command(async () => await ExecuteFormatCommand("underline"));
            AlignLeftCommand = new Command(async () => await ExecuteAlignmentCommand("justifyLeft", nameof(IsAlignLeft)));
            AlignCenterCommand = new Command(async () => await ExecuteAlignmentCommand("justifyCenter", nameof(IsAlignCenter)));
            AlignRightCommand = new Command(async () => await ExecuteAlignmentCommand("justifyRight", nameof(IsAlignRight)));
            AlignJustifyCommand = new Command(async () => await ExecuteAlignmentCommand("justifyFull", nameof(IsAlignJustify)));
            BulletListCommand = new Command(async () => await ExecuteFormatCommand("insertUnorderedList"));
            NumberedListCommand = new Command(async () => await ExecuteFormatCommand("insertOrderedList"));
            UndoCommand = new Command(async () => await ExecuteFormatCommand("undo"));
            RedoCommand = new Command(async () => await ExecuteFormatCommand("redo"));
            ClearFormattingCommand = new Command(async () => await ExecuteFormatCommand("removeFormat"));
            SaveCommand = new Command(async () => await SaveDocumentAsync());
            
            FontFamilyChangedCommand = new Command<string>(async (font) => await SetFontFamilyAsync(font));
            FontSizeChangedCommand = new Command<int>(async (size) => await SetFontSizeAsync(size));
            TextColorChangedCommand = new Command<string>(async (color) => await SetTextColorAsync(color));
            HighlightColorChangedCommand = new Command<string>(async (color) => await SetHighlightColorAsync(color));
            LineSpacingChangedCommand = new Command<double>(async (spacing) => await SetLineSpacingAsync(spacing));
            ParagraphSpacingChangedCommand = new Command<int>(async (spacing) => await SetParagraphSpacingAsync(spacing));
        }

        public void SetJavaScriptEvaluator(Func<string, Task<string>> evaluator)
        {
            _evaluateJavaScriptAsync = evaluator;
        }

        public async Task LoadDocumentAsync(int documentId)
        {
            var document = await _databaseService.GetDocumentAsync(documentId);
            if (document != null)
            {
                _currentDocument = document;
                DocumentTitle = document.Title;
                LoadHtmlContent?.Invoke(this, document.HtmlContent);
            }
        }

        public async Task NewDocumentAsync()
        {
            _currentDocument = new Document();
            DocumentTitle = "Untitled Document";
            LoadHtmlContent?.Invoke(this, string.Empty);
        }

        public async Task SaveDocumentAsync()
        {
            if (_evaluateJavaScriptAsync != null)
            {
                try
                {
                    var html = await _evaluateJavaScriptAsync("getHtmlContent()");
                    _currentDocument.HtmlContent = html ?? string.Empty;
                    _currentDocument.Title = DocumentTitle;
                    await _databaseService.SaveDocumentAsync(_currentDocument);
                    DocumentSaved?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception)
                {
                }
            }
        }

        public async Task OnContentChangedAsync()
        {
            _autoSaveCts?.Cancel();
            _autoSaveCts = new CancellationTokenSource();
            
            try
            {
                await Task.Delay(2000, _autoSaveCts.Token);
                await SaveDocumentAsync();
            }
            catch (TaskCanceledException)
            {
            }
        }

        public async Task UpdateFormattingStateAsync()
        {
            if (_evaluateJavaScriptAsync != null)
            {
                try
                {
                    var result = await _evaluateJavaScriptAsync("getActiveFormatting()");
                    if (!string.IsNullOrEmpty(result))
                    {
                        var state = System.Text.Json.JsonSerializer.Deserialize<FormattingState>(result);
                        if (state != null)
                        {
                            IsBold = state.Bold;
                            IsItalic = state.Italic;
                            IsUnderline = state.Underline;
                            IsAlignLeft = state.JustifyLeft;
                            IsAlignCenter = state.JustifyCenter;
                            IsAlignRight = state.JustifyRight;
                            IsAlignJustify = state.JustifyFull;
                            IsBulletList = state.InsertUnorderedList;
                            IsNumberedList = state.InsertOrderedList;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        private async Task ExecuteFormatCommand(string command)
        {
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"formatText('{command}')");
                await UpdateFormattingStateAsync();
            }
        }

        private async Task ExecuteAlignmentCommand(string command, string propertyName)
        {
            if (_evaluateJavaScriptAsync != null)
            {
                IsAlignLeft = propertyName == nameof(IsAlignLeft);
                IsAlignCenter = propertyName == nameof(IsAlignCenter);
                IsAlignRight = propertyName == nameof(IsAlignRight);
                IsAlignJustify = propertyName == nameof(IsAlignJustify);
                
                await _evaluateJavaScriptAsync($"formatText('{command}')");
            }
        }

        private async Task SetFontFamilyAsync(string fontFamily)
        {
            SelectedFontFamily = fontFamily;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setFontFamily('{fontFamily}')");
            }
        }

        private async Task SetFontSizeAsync(int fontSize)
        {
            SelectedFontSize = fontSize;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setFontSize({fontSize})");
            }
        }

        private async Task SetTextColorAsync(string color)
        {
            SelectedTextColor = color;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setTextColor('{color}')");
            }
        }

        private async Task SetHighlightColorAsync(string color)
        {
            SelectedHighlightColor = color;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setHighlightColor('{color}')");
            }
        }

        private async Task SetLineSpacingAsync(double spacing)
        {
            SelectedLineSpacing = spacing;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setLineSpacing({spacing})");
            }
        }

        private async Task SetParagraphSpacingAsync(int spacing)
        {
            SelectedParagraphSpacing = spacing;
            if (_evaluateJavaScriptAsync != null)
            {
                await _evaluateJavaScriptAsync($"setParagraphSpacing({spacing})");
            }
        }

        private class FormattingState
        {
            public bool Bold { get; set; }
            public bool Italic { get; set; }
            public bool Underline { get; set; }
            public bool JustifyLeft { get; set; }
            public bool JustifyCenter { get; set; }
            public bool JustifyRight { get; set; }
            public bool JustifyFull { get; set; }
            public bool InsertOrderedList { get; set; }
            public bool InsertUnorderedList { get; set; }
        }
    }
}
