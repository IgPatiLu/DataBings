
using DataBindings.Coleccion.Models;
using Microsoft.Maui.Platform;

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

			Nombre = "Nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = true,

		});

		_Origenes.Add(new OrigenDelPaquete
		{
			Nombre = "Microsoft Visual Studio Offline Package",

			Origen = "C:\\Program Files (x86)\\Micrsoft SDKs\\NugetPackages\\",

			EstaHabilitado = true,
		});

	}


	private void ActualizaCamposDeEntrada()
	{
		var Origen = OrigenesListView.SelectedItem as OrigenDelPaquete;
		if (Origen != null)
		{
			NombreEntry.Text = Origen.Nombre;
			OrigenEntry.Text = Origen.Origen;
		}
		else
		{
			NombreEntry.Text = string.Empty;
			OrigenEntry.Text = string.Empty;
		}
	}
	private void OnAddButtonClicked(object sender, EventArgs e)
	{
		var Origen = new OrigenDelPaquete
		{
			Nombre = "Nombre del origen del paquete",

			Origen = "c:\\Program Files (x86)\\Microsoft SDks\\NugetPackage\\",

			EstaHabilitado = false,

		};
		_Origenes.Add(Origen);

		OrigenesListView.ItemsSource = null;
		OrigenesListView.ItemsSource = _Origenes;
		OrigenesListView.SelectedItem = Origen;
		ActualizaCamposDeEntrada();

	}
	private void OnRemoveButtonClicked(object sender, EventArgs e)
	{
		OrigenDelPaquete seleccionado =
			(OrigenDelPaquete)OrigenesListView.SelectedItem;
		if (seleccionado != null)
		{
			var Indice = _Origenes.IndexOf(seleccionado);
			OrigenDelPaquete nuevoSeleccionado;
			if (Indice < _Origenes.Count -1)
			{
				nuevoSeleccionado = _Origenes[Indice + 1];
			}
				else
			{
				if (_Origenes.Count > 1)
				{
					nuevoSeleccionado = _Origenes[_Origenes.Count - 2];
                }
				else
				{
					nuevoSeleccionado = null;
				}
		
			
		}
				
			_Origenes.Remove(seleccionado);
			OrigenesListView.ItemsSource = null;
			OrigenesListView.ItemsSource = _Origenes;
			//if (nuevoSeleccionado != null)


			OrigenesListView.SelectedItem = nuevoSeleccionado;
			ActualizaCamposDeEntrada();
		}
	}
	




	private void OnActualizarButtonClicked(object sender, EventArgs e)
	{
		OrigenDelPaquete? seleccionado = OrigenesListView.SelectedItem as OrigenDelPaquete;
			if (seleccionado != null)
		{
			seleccionado.Nombre = NombreEntry.Text;
			seleccionado.Origen = OrigenEntry.Text;
			OrigenesListView.ItemsSource = null;
			OrigenesListView.ItemsSource = _Origenes;


		}
	}

    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ActualizaCamposDeEntrada();
    }
}
