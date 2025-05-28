namespace MauiAppFormatura
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {

                

            }
            catch (Exception ex) 
            {
                DisplayAlert("Ops!", ex.Message, "Fechar");
            }
        }
    }

}
