using DataBindings.Coleccion.Models;

namespace DataBindings.Coleccion.Views;

public partial class MainPage : ContentPage
{
	private List<OrigenDelPaquete> _Origenes;
	public MainPage()
	{
		InitializeComponent();
		_Origenes = new List<OrigenDelPaquete>();
		CargarDatos();
		OrigenesListView.ItemsSource = _Origenes;
	}

	private void CargarDatos()
	{
		_Origenes.Add(new OrigenDelPaquete
		{
			Nombre = "nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = true
		});
        _Origenes.Add(new OrigenDelPaquete
        {
            Nombre = "Microsoft Visual Studio Offline Packages",
            Origen = "C:\\Program Files (x86)\\Microsoft SDKs\\NugetPackage\\",
            EstaHabilitado = true
        });
    }

    private void OnAddButton_Clicked(object sender, EventArgs e)
    {
        var origen = new OrigenDelPaquete
        {
            Nombre = "Nombre del Origen del paquete",
            Origen = "URL o ruta del origen del paquete",
            EstaHabilitado = false,
        };
        _Origenes.Add(origen);
        OrigenesListView.ItemsSource = null;
        OrigenesListView.ItemsSource = _Origenes;
        OrigenesListView.SelectedItem = origen;
        ActualizaCamposDeEntrada();
    }
    private void ActualizaCamposDeEntrada()
    {
        var origen = OrigenesListView.SelectedItem as OrigenDelPaquete;
        if ( origen != null)
        {
            NombreEntry.Text = origen.Nombre;
            OrigenEntry.Text = origen.Origen;
        }
        else
            {
            NombreEntry.Text = null;
            OrigenEntry.Text = null;
            }
    }

    private void OnRemoveButton_Clicked(object sender, EventArgs e)
    {
        OrigenDelPaquete Seleccionado = 
            (OrigenDelPaquete) OrigenesListView.SelectedItem;
        if (Seleccionado != null)
        {
            var indice = _Origenes.IndexOf(Seleccionado);
            OrigenDelPaquete? nuevoSeleccionado;
            if (indice < _Origenes.Count - 1)
            {
                nuevoSeleccionado = _Origenes[indice + 1];
            }
            else
            {
                if (_Origenes.Count > 1)
                {
                       nuevoSeleccionado = _Origenes[_Origenes.Count - 2];
                }
                else
                {
                    nuevoSeleccionado=null;
                }
            }
           _Origenes.Remove(Seleccionado);
            OrigenesListView.ItemsSource = null;
            OrigenesListView.ItemsSource = _Origenes;
            OrigenesListView.SelectedItem = nuevoSeleccionado;
            ActualizaCamposDeEntrada();
        }
       
    } 
    private void OnActualizarButton_Clicked(object sender, EventArgs e)
    {
        OrigenDelPaquete? seleccioando = 
            OrigenesListView.SelectedItem as OrigenDelPaquete;
        if (seleccioando != null)
        {
            seleccioando.Nombre = NombreEntry.Text;
            seleccioando.Origen = OrigenEntry.Text;
            OrigenesListView.ItemsSource = null;
            OrigenesListView.ItemsSource = _Origenes;
        }
    }

    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
       ActualizaCamposDeEntrada();
    }
}