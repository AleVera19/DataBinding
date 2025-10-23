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
            ConteoLabel.Text = _contador.ToString();
        }
        private void Button_Clicked(object sender, EventArgs e)
        {
            _contador.contador();
            ConteoLabel.Text = _contador.Conteo.ToString();
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {
            _contador.reinicia();
            ConteoLabel.Text = _contador.Conteo.ToString();
        }
    }
}
