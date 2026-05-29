using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ej10
{
    public class Animal
    {
        public string Nombre { get; }
        public string Raza { get; }
        public Animal(string nombre, string raza)
        {
            Nombre = nombre;
            Raza = raza;
        }
        public virtual string HacerSonido()
        {
            return "sonidoGenerico";
        }
        public void Respirar()
        {
        }
    }
    public class Perro : Animal
    {
        public Perro(string nombre, string raza) : base(nombre, raza)
        {
        }
        public override string HacerSonido()
        {
            return "Woof";
        }
    }
    public class Gato : Animal
    {
        public Gato(string nombre, string raza) : base(nombre, raza)
        {
        }
        public override string HacerSonido()
        {
            return "Miau";
        }
    }

    public class Persona
    {
        public int Dni { get; }
        public string Nombre { get; }

        private List<Animal> mascotasAdoptadas;

        public Persona(int dni, string nombre)
        {
            Dni = dni;
            Nombre = nombre;
            mascotasAdoptadas = new List<Animal>();
        }

        public void AdoptarMascota(Animal animal)
        {
            mascotasAdoptadas.Add(animal);
        }

        public IReadOnlyList<Animal> ObtenerMascotas()
        {
            return mascotasAdoptadas.AsReadOnly();
        }
    }

    public class CentroAdopcion
    {
        public List<Animal> AnimalesDisponibles { get; } = new List<Animal>();
        public List<Persona> PersonasRegistradas { get; } = new List<Persona>();
    }


    internal class Program
    {
        static List<Animal> listAnimal = new List<Animal>();

        public static void Agregar(string nombre, string raza)
        {
            listAnimal.Add(new Animal(nombre, raza));
        }

        static void Main(string[] args)
        {
            CentroAdopcion refugio = new CentroAdopcion();

            refugio.AnimalesDisponibles.Add(new Perro("Boby", "Bulldog"));
            refugio.AnimalesDisponibles.Add(new Gato("Paca", "Rex"));

            refugio.PersonasRegistradas.Add(new Persona(1111, "Juan Perez"));
            refugio.PersonasRegistradas.Add(new Persona(2222, "Maria Gomez"));

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Sistema de adopción de mascotas");
                Console.WriteLine("1. Mostrar animales disponibles");
                Console.WriteLine("2. Registrar a una nueva persona");
                Console.WriteLine("3. Adoptar una mascota");
                Console.WriteLine("4. Mostrar adoptantes y sus mascotas");
                Console.WriteLine("5. Salir");

                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        Animales(refugio.AnimalesDisponibles);
                        break;
                    case "2":
                        RegistrarPersona(refugio.PersonasRegistradas);
                        break;
                    case "3":
                        Adoptar(refugio);
                        break;
                    case "4":
                        Adoptantes(refugio.PersonasRegistradas);
                        break;
                    case "5":
                        Console.Clear();
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void RegistrarPersona(List<Persona> personas)
        {
            Console.WriteLine("Registro de personas");
            Console.Write("Ingrese el nombre de la persona: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese el DNI: ");
            if (int.TryParse(Console.ReadLine(), out int dni))
            {
                Persona nuevaPersona = new Persona(dni, nombre);
                personas.Add(nuevaPersona);
                Console.WriteLine("Registro exitoso");
            }
            else
            {
                Console.WriteLine("Error: El DNI debe ser un número válido.");
            }

            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }

        static void Animales(List<Animal> animales)
        {
            Console.WriteLine("Animalitos disponibles:");
            if (animales.Count == 0)
            {
                Console.WriteLine("No hay animalitos disponibles.");
            }
            else
            {
                for (int i = 0; i < animales.Count; i++)
                {
                    Animal a = animales[i];
                    Console.WriteLine($"{i + 1}. Tipo: {a.GetType().Name} | Nombre: {a.Nombre} | Raza: {a.Raza} | Sonido: {a.HacerSonido()}");
                }
            }

            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }

        static void Adoptar(CentroAdopcion refugio)
        {
            Console.WriteLine("Adoptar");

            if (refugio.AnimalesDisponibles.Count == 0)
            {
                Console.WriteLine("No hay animalitos disponibles para adoptar.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el DNI del adoptante: ");
            if (!int.TryParse(Console.ReadLine(), out int dniBuscado))
            {
                Console.WriteLine("DNI inválido.");
                Console.ReadKey();
                return;
            }

            Persona adoptante = null;
            for (int i = 0; i < refugio.PersonasRegistradas.Count; i++)
            {
                if (refugio.PersonasRegistradas[i].Dni == dniBuscado)
                {
                    adoptante = refugio.PersonasRegistradas[i];
                    break;
                }
            }

            Console.WriteLine("Seleccione el número del animalito que desea adoptar:");
            for (int i = 0; i < refugio.AnimalesDisponibles.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {refugio.AnimalesDisponibles[i].Nombre} ({refugio.AnimalesDisponibles[i].GetType().Name})");
            }

            Console.Write("Número de animalito: ");
            if (int.TryParse(Console.ReadLine(), out int seleccion) && seleccion > 0 && seleccion <= refugio.AnimalesDisponibles.Count)
            {
                int indiceAnimal = seleccion - 1;
                Animal animalElegido = refugio.AnimalesDisponibles[indiceAnimal];

                adoptante.AdoptarMascota(animalElegido);

                refugio.AnimalesDisponibles.RemoveAt(indiceAnimal);

                Console.WriteLine($"{adoptante.Nombre} ha adoptado a {animalElegido.Nombre}!");
            }
            else
            {
                Console.WriteLine("Selección de animalito inválido.");
            }

            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }
        static void Adoptantes(List<Persona> personas)
        {
            Console.WriteLine("Lista de animales y adoptantes");
            if (personas.Count == 0)
            {
                Console.WriteLine("No hay personas registradas.");
            }
            else
            {
                for (int i = 0; i < personas.Count; i++)
                {
                    Persona p = personas[i];
                    Console.WriteLine($"\nAdoptante: {p.Nombre} (DNI: {p.Dni})");

                    IReadOnlyList<Animal> mascotas = p.ObtenerMascotas();
                    if (mascotas.Count == 0)
                    {
                        Console.WriteLine("  -> No ha adoptado ninguna mascota aún.");
                    }
                    else
                    {
                        for (int j = 0; j < mascotas.Count; j++)
                        {
                            Console.WriteLine($"  -> Mascota: {mascotas[j].Nombre} | Tipo: {mascotas[j].GetType().Name} | Raza: {mascotas[j].Raza}");
                        }
                    }
                }
            }

            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
        }
    }
}