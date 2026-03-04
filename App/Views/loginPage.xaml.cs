using System.ComponentModel.DataAnnotations;

namespace App.Views;

public partial class loginPage : ContentPage
{
    
    public string Email { get; set; }
    public string Password { get; set; }
    public loginPage()
	{
		InitializeComponent();
        emailInput.Text = Email;
        passInput.Text = Password;
	}

  

    private void LoginClicked(object sender, EventArgs e)
    {
        //DisplayAlert("Chesk Data", $"email: {emailInput.Text}, password :{passInput.Text}", "OK");
        DisplayAlert("Chesk Data", $"email: {Email}, password :{Password}", "OK");
    }
}