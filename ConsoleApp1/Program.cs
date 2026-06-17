using System;

class ProyectoMinero
{
    public string Nombre { get; set; }
    public double Inversion { get; set; }

    public ProyectoMinero(string nombre, double inversion)
    {
        Nombre = nombre;
        Inversion = inversion;
    }
}

class Program
{
    static void Main()
    {
        ProyectoMinero[] proyectos =
        {
            new ProyectoMinero("Reposición Ferrobamba", 1753),
            new ProyectoMinero("Coimolache Sulfuros", 598),
            new ProyectoMinero("Mina Justa Subterránea", 500)
        };

        Console.WriteLine("===== SISTEMA DE PROYECTOS MINEROS =====");

        double total = 0;

        foreach (ProyectoMinero proyecto in proyectos)
        {
            Console.WriteLine("Proyecto: " + proyecto.Nombre);
            Console.WriteLine("Inversión: US$ " + proyecto.Inversion + " millones");
            Console.WriteLine("----------------------------------");

            total += proyecto.Inversion;
        }

        Console.WriteLine("Inversión Total: US$ " + total + " millones");
    }
}