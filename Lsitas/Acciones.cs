using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lsitas
{
    internal class Acciones
    {
        public List<string> listanombres = new List<string>();
        public Acciones(string nombre, string carrera)
        {
            Nombre = nombre;
            Carrera = carrera;
        }
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public void agragar()
        {
            Console.WriteLine("Dame nombre: ");
            string nombre = Console.ReadLine();
            listanombres.Add(nombre);
        }
        public void mostrarinfo()
        {
            Console.WriteLine($"Tu nombre: {Nombre}");
            Console.WriteLine($"Tu carrera: {Carrera}");
        }
        public void mostrar()
        {
            foreach (var item in listanombres)
            {
                Console.WriteLine(item);
            }
           

        }
    }
}

