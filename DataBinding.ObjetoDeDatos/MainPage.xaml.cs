using DataBinding.ObjetoDeDatos.Models;

namespace DataBinding.ObjetoDeDatos
{
    public partial class MainPage : ContentPage
    {

        private Contador _contador;

        public MainPage()
        {
            InitializeComponent();
            _contador = new Contador();
            BindingContext = _contador;
        }
        private void Button_Clicked(object sender, EventArgs e)
        {
            _contador.contador();
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {
            _contador.reinicia();
        }
    }
}
