namespace MauiAppTimeT
{
    public partial class App : Application
    {
        public App(SupabaseService supabase)
        {
            InitializeComponent();
            MainPage = new ContentPage
            {
                Content = new Label
                {
                    Text = supabase.Client != null ? "Conectado ao Supabase!" : "Falha na conexão",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                }
            };
        }
    }
}
