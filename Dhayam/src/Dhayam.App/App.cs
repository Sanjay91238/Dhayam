namespace Dhayam.App;

public class App : Application
{
    protected override Window CreateWindow(IActivationState? state) => new(new GamePage()) { Title = "Dhayam" };
}
