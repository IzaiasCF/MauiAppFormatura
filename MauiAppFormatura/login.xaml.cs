namespace MauiAppFormatura;

public partial class login : ContentPage
{
	public login()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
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
				
			}


		} catch (Exception ex) 
		{
			DisplayAlert("Ops!", ex.Message, "Fechar");
		}
    }
}