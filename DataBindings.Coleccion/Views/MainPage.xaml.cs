
using DataBindings.Coleccion.Models;

using System.Collections.ObjectModel;

namespace DataBindings.Coleccion.Views;

public partial class MainPage : ContentPage
{
	private OrigenDelPaquete? _OrigenSeleccionado;
	private string _nombredelOrigen = string.Empty;
	private string _rutadelOrigen = string.Empty;

	public ObservableCollection<OrigenDelPaquete> Origenes { get; }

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
		get => _nombredelOrigen;
		set
		{
			if (_nombredelOrigen != value)
			{
				_nombredelOrigen = value;
				OnPropertyChanged(nameof(NombreDelOrigen));
			}
		}

	}
	public string RutaDelOrigen
	{
		get => _rutadelOrigen;
		set
		{
			if (_rutadelOrigen != value)
			{
				_rutadelOrigen = value;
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

			Nombre = "Nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = true,

		});

		Origenes.Add(new OrigenDelPaquete
		{
			Nombre = "Microsoft Visual Studio Offline Package",

			Origen = "C:\\Program Files (x86)\\Micrsoft SDKs\\NugetPackages\\",

			EstaHabilitado = true,
		});

	}

	private void OnAddButtonClicked(object sender, EventArgs e)
	{
		var Origen = new OrigenDelPaquete
		{
			Nombre = "Nombre del origen del paquete",

			Origen = "c:\\Program Files (x86)\\Microsoft SDks\\NugetPackage\\",

			EstaHabilitado = false,

		};
		Origenes.Add(Origen);
		OrigenSeleccionado = Origen;
	}
	//OrigenesListView.ItemsSource = null;
	//OrigenesListView.ItemsSource = _Origenes;
	//OrigenesListView.SelectedItem = Origen;
	//ActualizaCamposDeEntrada();


	private void OnRemoveButtonClicked(object sender, EventArgs e)
	{
		
		if (OrigenSeleccionado != null)
		{
			var Indice = Origenes.IndexOf(OrigenSeleccionado);
			OrigenDelPaquete? nuevoSeleccionado;
			if (Indice < Origenes.Count - 1)
			{
				nuevoSeleccionado = Origenes[Indice + 1];
			}
			else
			{
				if (Origenes.Count > 1)
				{
					nuevoSeleccionado = Origenes[Origenes.Count - 2];
				}
				else
				{
					nuevoSeleccionado = null;
				}


			}
			Origenes.Remove(OrigenSeleccionado);
			OrigenSeleccionado = nuevoSeleccionado;

		}
	}





	private void OnActualizarButtonClicked(object sender, EventArgs e)

	{

		if (OrigenSeleccionado != null)
		{
			if (!OrigenSeleccionado.Nombre.Equals(NombreDelOrigen)
			&& !OrigenSeleccionado.Origen.Equals(RutaDelOrigen))
			{
				OrigenSeleccionado.Nombre = NombreDelOrigen;
				OrigenSeleccionado.Origen = RutaDelOrigen;
			}
		}
	}



	private void OnSelectedOrigenesListView(object sender, SelectionChangedEventArgs e)
	{
		if (OrigenSeleccionado != null)
		{
			NombreDelOrigen = OrigenSeleccionado.Nombre;
			RutaDelOrigen = OrigenSeleccionado.Origen;
		}
		else
		{
			NombreDelOrigen = string.Empty;
			RutaDelOrigen = string.Empty;
		}
	}
}
