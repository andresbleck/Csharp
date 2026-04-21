using System;
using System.Collections.Generic;

// Clase Vehiculo
class Vehiculo
{
    public int Id { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Anio { get; set; }
}

// Programa principal
class Program
{
    static List<Vehiculo> vehiculos = new List<Vehiculo>();
    static int contadorId = 1;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- SISTEMA DE VEHÍCULOS ---");
            Console.WriteLine("1 - Agregar vehículo");
            Console.WriteLine("2 - Ver vehículos");
            Console.WriteLine("3 - Editar vehículo");
            Console.WriteLine("4 - Eliminar vehículo");
            Console.WriteLine("5 - Salir");

            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarVehiculo();
                    break;

                case "2":
                    VerVehiculos();
                    break;

                case "3":
                    EditarVehiculo();
                    break;

                case "4":
                    EliminarVehiculo();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }
        }
    }



    //Fucniones para cada opción

    static void AgregarVehiculo()
    {
        Console.Write("Ingrese marca: ");
        string marca = Console.ReadLine();

        Console.Write("Ingrese modelo: ");
        string modelo = Console.ReadLine();

        Console.Write("Ingrese año: ");
        int anio = int.Parse(Console.ReadLine());

        Vehiculo v = new Vehiculo
        {
            Id = contadorId++,
            Marca = marca,
            Modelo = modelo,
            Anio = anio
        };

        vehiculos.Add(v);

        Console.WriteLine("Vehículo agregado correctamente!");
    }

    static void VerVehiculos()
    {
        if (vehiculos.Count == 0)
        {
            Console.WriteLine("No hay vehículos cargados.");
            return;
        }

        Console.WriteLine("\n--- LISTA DE VEHÍCULOS ---");

        foreach (var v in vehiculos)
        {
            Console.WriteLine($"ID: {v.Id} - {v.Marca} {v.Modelo} ({v.Anio})");
        }
    }

    static void EditarVehiculo()
    {
        int id = LeerNumero("Ingrese ID del vehículo a editar: ");

        var vehiculo = vehiculos.Find(v => v.Id == id);

        if (vehiculo == null)
        {
            Console.WriteLine("Vehículo no encontrado.");
            return;
        }

        Console.Write("Nueva marca: ");
        vehiculo.Marca = Console.ReadLine();

        Console.Write("Nuevo modelo: ");
        vehiculo.Modelo = Console.ReadLine();

        Console.Write("Nuevo año: ");
        vehiculo.Anio = int.Parse(Console.ReadLine());

        Console.WriteLine("Vehículo actualizado!");
    }

    static void EliminarVehiculo()
    {
        int id = LeerNumero("Ingrese ID del vehículo a eliminar: ");

        var vehiculo = vehiculos.Find(v => v.Id == id);

        if (vehiculo == null)
        {
            Console.WriteLine("Vehículo no encontrado.");
            return;
        }

        vehiculos.Remove(vehiculo);

        Console.WriteLine("Vehículo eliminado!");
    }

    //Funcion para Leer numeros
    static int LeerNumero(string mensaje)
    {
        int numero;

        while (true)
        {
            Console.Write(mensaje);
            string input = Console.ReadLine();

            if (int.TryParse(input, out numero))
            {
                return numero;
            }

            Console.WriteLine("⚠ Ingrese un número válido.");
        }
    }
}