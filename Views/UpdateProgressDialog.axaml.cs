using Avalonia.Controls;
using Avalonia.Threading;

namespace CursorPace.Views;

public partial class UpdateProgressDialog : Window
{
    public UpdateProgressDialog()
    {
        InitializeComponent();
        Title = T("Updating CursorPace");
        TitleText.Text = T("Updating CursorPace");
        StatusText.Text = T("Downloading the update...");
        ProgressBar.IsIndeterminate = true;
    }

    public void Report(double value)
    {
        void Apply()
        {
            if (value < 0)
            {
                ProgressBar.IsIndeterminate = true;
                return;
            }

            ProgressBar.IsIndeterminate = false;
            ProgressBar.Value = Math.Clamp(value, 0, 1);
        }

        if (Dispatcher.UIThread.CheckAccess())
            Apply();
        else
            Dispatcher.UIThread.Post(Apply);
    }

    public void SetStatus(string status)
    {
        void Apply() => StatusText.Text = status;

        if (Dispatcher.UIThread.CheckAccess())
            Apply();
        else
            Dispatcher.UIThread.Post(Apply);
    }
}
