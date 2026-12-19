using System.Windows;

namespace CrystalVisuals;

public partial class AccountDialog : Window
{
    public string PlayerName => NameBox.Text;

    public AccountDialog() => InitializeComponent();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Введите игровой ник.", "Crystal Visuals",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
