using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoologicco
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string Zoolgogico = "Safari", direccion = "Puebla, Zaragoza", telefono = "Tel. 54321", reporte1 = "Reporte del animal 1", reporte2 = "Reporte del animal 2";
            string NombreAnimal1, especie1, doctorasignado1, habitad1, tipocomida1;
            int edad1, peso1, estatura1;
            int ancho = 40;
            string NombreAnimal2, especie2, doctorasignado2, habitad2, tipocomida2;
            int edad2, peso2, estatura2;
            string Nota;
            string borde1 = new string('=', ancho + 4);
            Console.WriteLine(borde1);
            Console.WriteLine("Bienvenido");
            Console.WriteLine(borde1);
            Console.WriteLine("Ingrese los datos del primer animal");
            Console.WriteLine("Nombre: ");
            NombreAnimal1 = Console.ReadLine();
            Console.WriteLine("Especie: ");
            especie1 = Console.ReadLine();
            Console.WriteLine("Habitad: ");
            habitad1 = Console.ReadLine();
            Console.WriteLine("Tipo de comida: ");
            tipocomida1 = Console.ReadLine();
            Console.WriteLine("Edad: ");
            edad1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Peso: ");
            peso1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Estatura: ");
            estatura1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Medico asignado: ");
            doctorasignado1 = Console.ReadLine();
            Console.WriteLine("Ingrese los datos del segundo animal");
            Console.WriteLine("Nombre: ");
            NombreAnimal2 = Console.ReadLine();
            Console.WriteLine("Especie: ");
            especie2 = Console.ReadLine();
            Console.WriteLine("Habitad: ");
            habitad2 = Console.ReadLine();
            Console.WriteLine("Tipo de comida: ");
            tipocomida2 = Console.ReadLine();
            Console.WriteLine("Edad: ");
            edad2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Peso: ");
            peso2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Estatura: ");
            estatura2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Medico asignado: ");
            doctorasignado2 = Console.ReadLine();
            Console.WriteLine(borde1);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.WriteLine(borde1);
            Console.WriteLine("| " + Zoolgogico.PadRight(ancho) + " |");
            Console.WriteLine("| " + direccion.PadRight(ancho) + " |");
            Console.WriteLine("| " + telefono.PadRight(ancho) + " |");
            Console.WriteLine("| " + reporte1.PadRight(ancho) + " |");

            Console.WriteLine("| " + ("Nombre del animal: " + NombreAnimal1).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Especie del animal: " + especie1).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Habitad del animal: " + habitad1).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Comida del animal: " + tipocomida1).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Edad del animal: " + edad1).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Peso del animal: " + peso1 + "Kg").PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Estatura del animal: " + estatura1 + "cm").PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Médico asignado: " + doctorasignado1).PadRight(ancho) + " |");
            if (edad1 < 3)
            {
                Nota = "Cachorro";
            }
            else if (edad1 > 12)
            {
                Nota = "Cenil";
            }
            else
            {
                Nota = "Madurez";
            }
            Console.WriteLine("| " + ("Nota: " + Nota).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Fin del reporte ").PadRight(ancho) + " |");
            Console.WriteLine(borde1);
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.WriteLine(borde1);
            Console.WriteLine("| " + Zoolgogico.PadRight(ancho) + " |");
            Console.WriteLine("| " + direccion.PadRight(ancho) + " |");
            Console.WriteLine("| " + telefono.PadRight(ancho) + " |");
            Console.WriteLine("| " + reporte1.PadRight(ancho) + " |");

            Console.WriteLine("| " + ("Nombre del animal: " + NombreAnimal2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Especie del animal: " + especie2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Habitad del animal: " + habitad2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Comida del animal: " + tipocomida2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Edad del animal: " + edad2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Peso del animal: " + peso2 + "Kg").PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Estatura del animal: " + estatura2 + "cm").PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Médico asignado: " + doctorasignado2).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Nota: " + Nota).PadRight(ancho) + " |");
            Console.WriteLine("| " + ("Fin del reporte ").PadRight(ancho) + " |");
            Console.WriteLine(borde1);

        }
    }
}