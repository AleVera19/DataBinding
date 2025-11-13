using DataBindings.Coleccion.Models;
using System.Collections.ObjectModel;

namespace DataBindings.Coleccion.Views;

public partial class MainPage : ContentPage
{
    private OrigenDelPaquete? _OrigenSeleccionado;
    private string _NombreDelOrigen = string.Empty;
    private string _RutaDelOrigen = string.Empty;

    public ObservableCollection<OrigenDelPaquete > Origenes
    {
        get;
    }

    public OrigenDelPaquete? OrigenSeleccionado
    {
        get => _OrigenSeleccionado;
        set
        {
            if (_OrigenSeleccionado != value)
            {
                _OrigenSeleccionado = value;
                OnPropertyChanged(nameof(OrigenSeleccionado));
            }
        }
    }

    public string NombreDelOrigen
    {
        get => _NombreDelOrigen;
        set
        {
            if ( _NombreDelOrigen != value)
            {
                _NombreDelOrigen = value;
                OnPropertyChanged (nameof(NombreDelOrigen));
            }
        }

    }
    public string RutaDelOrigen
    {
        get => _RutaDelOrigen;
        set
        {
            if (_RutaDelOrigen != value)
            {
                _RutaDelOrigen= value;
                OnPropertyChanged(nameof(RutaDelOrigen));
            }
        }
    }

	public MainPage()
	{
		InitializeComponent();
		Origenes = new ObservableCollection<OrigenDelPaquete>();
		CargarDatos();
        BindingContext = this;
        OrigenSeleccionado = Origenes[0];
	}

	private void CargarDatos()
	{
		Origenes.Add(new OrigenDelPaquete
		{
			Nombre = "nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = true
		});
        Origenes.Add(new OrigenDelPaquete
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
        Origenes.Add(origen);
        OrigenSeleccionado = origen;
    }

    private void OnRemoveButton_Clicked(object sender, EventArgs e)
    {
        if (OrigenSeleccionado != null)
        {
            var indice = Origenes.IndexOf(OrigenSeleccionado);
            OrigenDelPaquete? nuevoSeleccionado;
            if (indice < Origenes.Count - 1)
            {
                nuevoSeleccionado = Origenes[indice + 1];
            }
            else
            {
                if (Origenes.Count > 1)
                {
                       nuevoSeleccionado = Origenes[Origenes.Count - 2];
                }
                else
                {
                    nuevoSeleccionado=null;
                }
            }
           Origenes.Remove(OrigenSeleccionado);
            this.OrigenSeleccionado = nuevoSeleccionado;
        }
       
    } 
    private void OnActualizarButton_Clicked(object sender, EventArgs e)
    {
        if (OrigenSeleccionado != null)
        {
            if (!OrigenSeleccionado.Nombre.Equals(NombreDelOrigen)
                || !OrigenSeleccionado.Origen.Equals(RutaDelOrigen))
            {
                OrigenSeleccionado.Nombre = NombreDelOrigen;
                OrigenSeleccionado.Origen = RutaDelOrigen;
            }
        }
    }
    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrigenSeleccionado != null)
        {
            NombreDelOrigen = OrigenSeleccionado.Nombre;
            RutaDelOrigen = OrigenSeleccionado.Origen;
        }
        else
        {
            NombreDelOrigen = String.Empty;
            RutaDelOrigen= String.Empty;
        }

    }
}