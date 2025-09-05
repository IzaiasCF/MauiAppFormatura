namespace MauiAppFormatura;

public partial class login : ContentPage
{
	public login()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{

			List<dadosUsuario> lista_usuarios = new List<dadosUsuario>()
			{
				new dadosUsuario()
				{
					Usuario = "Izaias",
					Senha = "123"
				},

				new dadosUsuario()
				{
					Usuario = "Beatriz",
					Senha = "456"
				}
			};

			dadosUsuario dados_digitados = new dadosUsuario()
			{
				Usuario = txt_usuario.Text,
				Senha = txt_senha.Text
			};

			// LINQ
			if (lista_usuarios.Any(i => (dados_digitados.Usuario == i.Usuario && dados_digitados.Senha == i.Senha) )) 
			{
				await SecureStorage.Default.SetAsync("usuario_logado", dados_digitados.Usuario);

                App.Current.MainPage = new Protegida();
			} else 
			{
				throw new Exception("Usuário ou senha incorretos.");
			}


		} catch (Exception ex) 
		{
			await DisplayAlert("Ops!", ex.Message, "Fechar");
		}
    }
}
