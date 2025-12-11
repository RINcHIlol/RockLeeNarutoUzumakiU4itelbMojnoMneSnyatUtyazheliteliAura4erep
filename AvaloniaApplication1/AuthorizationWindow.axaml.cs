using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.Context;
using System.Linq;

namespace AvaloniaApplication1;

public partial class AuthorizationWindow : Window
{
    public AuthorizationWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    { 
        LimaksimContext context = new LimaksimContext();

        if (LoginTextBox.Text != null && PasswordTextBox.Text != null)
        {
            var user = context.Customers.FirstOrDefault(x=>x.Login == LoginTextBox.Text && x.Password == PasswordTextBox.Text);
        }
    }
}