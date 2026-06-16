using Avalonia.Controls;
using Avalonia.Interactivity;
using Alcaldia_Bran.ViewModels;
using System;
using System.Threading.Tasks;

namespace Alcaldia_Bran;

public partial class MainWindow : Window
{
    MainWindowViewModel vm;

    Random rnd = new Random();

    public MainWindow()
    {
        InitializeComponent();

        vm = new MainWindowViewModel();

        DataContext = vm;

        btnGPS.Click += GPS;

        btnEnviar.Click += Enviar;

        btnBaches.Click += (_, __) =>
            Seleccionar("Baches");

        btnAlumbrado.Click += (_, __) =>
            Seleccionar("Alumbrado");

        btnBasura.Click += (_, __) =>
            Seleccionar("Basura");

        btnFugas.Click += (_, __) =>
            Seleccionar("Fugas");

        btnParques.Click += (_, __) =>
            Seleccionar("Parques");

        btnOtro.Click += (_, __) =>
            Seleccionar("Otro");
    }

    private void Seleccionar(string tipo)
    {
        vm.Tipo = tipo;

        btnBaches.IsChecked = false;
        btnAlumbrado.IsChecked = false;
        btnBasura.IsChecked = false;
        btnFugas.IsChecked = false;
        btnParques.IsChecked = false;
        btnOtro.IsChecked = false;

        switch (tipo)
        {
            case "Baches":
                btnBaches.IsChecked = true;
                break;

            case "Alumbrado":
                btnAlumbrado.IsChecked = true;
                break;

            case "Basura":
                btnBasura.IsChecked = true;
                break;

            case "Fugas":
                btnFugas.IsChecked = true;
                break;

            case "Parques":
                btnParques.IsChecked = true;
                break;

            case "Otro":
                btnOtro.IsChecked = true;
                break;
        }
    }

    private async void GPS(
        object sender,
        RoutedEventArgs e)
    {
        btnGPS.IsEnabled = false;

        btnGPS.Content =
            "Usando GPS...";

        await Task.Delay(1500);

        vm.Direccion =
            "Lat: 13.7041, Lng: -89.3567 · Cantón Lourdes";

        btnGPS.Content =
            "Usar GPS";

        btnGPS.IsEnabled = true;
    }

    private async void Enviar(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(
            vm.Nombre))
        {
            await Mensaje(
                "Ingrese nombre");
            return;
        }

        if (vm.RecibirSms &&
           string.IsNullOrWhiteSpace(
           vm.Telefono))
        {
            await Mensaje(
                "Ingrese teléfono");
            return;
        }

        int codigo =
            rnd.Next(10000, 99999);

        await Mensaje(
        $"Reporte #RC-{codigo} enviado. Recibirás respuesta en 5 días hábiles");
    }

    private async Task Mensaje(
        string texto)
    {
        Window w = new Window();

        w.Width = 350;
        w.Height = 180;

        w.Content =
            new TextBlock
            {
                Text = texto,
                Margin =
                new Avalonia.Thickness(20)
            };

        await w.ShowDialog(this);
    }
}