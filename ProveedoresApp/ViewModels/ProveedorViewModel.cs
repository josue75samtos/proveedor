
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ProveedoresApp.Models;

namespace ProveedoresApp.ViewModels;

public partial class ProveedorViewModel : ObservableObject
{
    private int _nextId = 1;

    public ObservableCollection<Proveedor> Proveedores { get; } = new();

    [ObservableProperty] private Proveedor? proveedorSeleccionado;

    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string empresa = string.Empty;
    [ObservableProperty] private string telefono = string.Empty;
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string direccion = string.Empty;

    [RelayCommand]
    void Agregar()
    {
        if (!Validar()) return;

        var p = new Proveedor
        {
            Id = _nextId++,
            Nombre = Nombre,
            Empresa = Empresa,
            Telefono = Telefono,
            Correo = Correo,
            Direccion = Direccion
        };

        Proveedores.Add(p);
        Console.WriteLine("Proveedor agregado");
        Limpiar();
    }

    [RelayCommand]
    void Editar()
    {
        if (ProveedorSeleccionado is null) return;
        if (!Validar()) return;

        ProveedorSeleccionado.Nombre = Nombre;
        ProveedorSeleccionado.Empresa = Empresa;
        ProveedorSeleccionado.Telefono = Telefono;
        ProveedorSeleccionado.Correo = Correo;
        ProveedorSeleccionado.Direccion = Direccion;

        Console.WriteLine("Proveedor editado");
    }

    [RelayCommand]
    void Eliminar()
    {
        if (ProveedorSeleccionado is null) return;

        Proveedores.Remove(ProveedorSeleccionado);
        Console.WriteLine("Proveedor eliminado");
        Limpiar();
    }

    partial void OnProveedorSeleccionadoChanged(Proveedor? value)
    {
        if (value is null) return;

        Nombre = value.Nombre;
        Empresa = value.Empresa;
        Telefono = value.Telefono;
        Correo = value.Correo;
        Direccion = value.Direccion;
    }

    bool Validar()
    {
        return !string.IsNullOrWhiteSpace(Nombre)
            && !string.IsNullOrWhiteSpace(Empresa)
            && !string.IsNullOrWhiteSpace(Telefono)
            && !string.IsNullOrWhiteSpace(Correo)
            && !string.IsNullOrWhiteSpace(Direccion);
    }

    void Limpiar()
    {
        ProveedorSeleccionado = null;
        Nombre = Empresa = Telefono = Correo = Direccion = string.Empty;
    }
}
