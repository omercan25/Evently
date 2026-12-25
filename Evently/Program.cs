using Evently.Forms;

namespace Evently;

internal static class Program
{
    /// Uygulamanın ana giriş noktasıdır.
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
