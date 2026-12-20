using System.Windows;

namespace SupermarketPos.Wpf;

public partial class LicenseActivationWindow : Window
{
    public LicenseActivationWindow()
    {
        InitializeComponent();
        MachineCodeBox.Text = LicenseStore.MachineCode;
        SerialBox.TextChanged += (_, _) => StatusText.Text = string.Empty;
    }

    private void Activate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!LicenseStore.TryActivate(SerialBox.Text, out string error))
            {
                StatusText.Text = error;
                return;
            }

            DialogResult = true;
        }
        catch (Exception exception)
        {
            StatusText.Text = exception.Message;
        }
    }
}
