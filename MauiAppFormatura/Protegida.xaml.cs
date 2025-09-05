namespace MauiAppFormatura;

public partial class Protegida : ContentPage
{
    public Protegida()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        bool confirmacao = await DisplayAlert("Tem certeza?", "Sair do App?", "Sim", "Não");

        if (confirmacao) 
        {
            SecureStorage.Default.Remove("usuario_logado");
            App.Current.MainPage = login();
        }
    }

    private Page? login()
    {
        throw new NotImplementedException();
    }
}