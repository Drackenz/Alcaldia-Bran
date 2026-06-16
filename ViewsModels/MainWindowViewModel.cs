using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Alcaldia_Bran.ViewModels;

public class MainWindowViewModel :
    INotifyPropertyChanged
{
    private string tipo = "Baches";

    private string direccion = "";

    private int severidad = 3;

    private string etiqueta = "Moderado";

    private bool recibirSms;

    private string nombre;

    private string telefono;

    private bool mostrarOtro;

    public event PropertyChangedEventHandler?
        PropertyChanged;

    private void Notificar(
        [CallerMemberName]
        string propiedad = "")
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(
                propiedad));
    }

    public string Tipo
    {
        get => tipo;

        set
        {
            tipo = value;

            MostrarOtro =
                value == "Otro";

            Notificar();
        }
    }

    public bool MostrarOtro
    {
        get => mostrarOtro;

        set
        {
            mostrarOtro = value;
            Notificar();
        }
    }

    public string Direccion
    {
        get => direccion;
        set
        {
            direccion = value;
            Notificar();
        }
    }

    public string Nombre
    {
        get => nombre;
        set
        {
            nombre = value;
            Notificar();
        }
    }

    public string Telefono
    {
        get => telefono;
        set
        {
            telefono = value;
            Notificar();
        }
    }

    public bool RecibirSms
    {
        get => recibirSms;
        set
        {
            recibirSms = value;
            Notificar();
        }
    }

    public int Severidad
    {
        get => severidad;

        set
        {
            severidad = value;

            switch (value)
            {
                case 1:
                    Etiqueta = "Leve";
                    break;

                case 2:
                    Etiqueta = "Bajo";
                    break;

                case 3:
                    Etiqueta = "Moderado";
                    break;

                case 4:
                    Etiqueta = "Alto";
                    break;

                case 5:
                    Etiqueta = "Urgente";
                    break;
            }

            Notificar();
        }
    }

    public string Etiqueta
    {
        get => etiqueta;

        set
        {
            etiqueta = value;
            Notificar();
        }
    }
}