using ConsoleApp1;
using static ConsoleApp1.AutoElectrico;

class Program
{
    static void Main(string[] args)
    {
        List<Vehiculo> inventario = new List<Vehiculo>();
            inventario.Add(new AutoElectrico("Tesla Model 3", 500));
            inventario.Add(new Camioneta("Toyota Hilux", true));
            inventario.Add(new AutoElectrico("Nissan Leaf", 270));
            inventario.Add(new Camioneta("Ford Ranger", false));

        Console.WriteLine("\n--- Encendiendo los vehículos del inventario ---");
        foreach (Vehiculo v in inventario)
        {
            Console.WriteLine(v.Arrancar());
        }
    }
}