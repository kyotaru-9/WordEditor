using WordEditor.Views;

namespace WordEditor
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute("editor", typeof(EditorPage));
            Routing.RegisterRoute("documents", typeof(DocumentListPage));
        }
    }
}
