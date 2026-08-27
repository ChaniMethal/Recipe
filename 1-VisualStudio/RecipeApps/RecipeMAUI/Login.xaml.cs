using Microsoft.Data.SqlClient;
using RecipeSystem;
using RecipeWinForm;
using System.Windows.Forms;

namespace RecipeMAUI;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void LoginBtn_Clicked(object sender, EventArgs e)
    {
        try
        {
            MessageLbl.Text = "";
            DBManager.SetConnectionString(App.ConnStringSetting, true, UserNameTxt.Text, PasswordTxt.Text);
            App.LoggedIn = true;
            await Navigation.PopModalAsync();
        }
        catch (SqlException ex)
        {
            await DisplayAlert(
                "SQL Error",
                "Number: " + ex.Number +
                "\n\nMessage: " + ex.Message +
                "\n\nServer: " + ex.Server,
                "OK"
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.ToString(),
                "OK"
            );
        }
    }

    private void CancelBtn_Clicked(object sender, EventArgs e)
    {
        Microsoft.Maui.Controls.Application.Current.Quit();
    }
}