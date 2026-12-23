namespace Dhayam.App;

public class GamePage : ContentPage
{
    private readonly WebView _view = new();

    public GamePage()
    {
        Content = _view;
        Loaded += async (_, _) =>
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("game.html");
            using var reader = new StreamReader(stream);
            _view.Source = new HtmlWebViewSource { Html = await reader.ReadToEndAsync() };
        };
    }
}
