using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lsitas
{
    internal class Program
    {
        public enum Menu
        {
            Agergar=1, Mostrar, Exportar
        }
        static void Main(string[] args)
        {
            Acciones acc=new Acciones("Aldo", "ISC");
            Console.WriteLine("Hola");
            acc.mostrarinfo();
            while (true)
            {
                switch (menu())
                {
                    case Menu.Agergar:
                        acc.agragar();
                        break;
                    case Menu.Mostrar:
                        acc.mostrar();
                        break;
                    case Menu.Exportar:
                        
                        break;
                    default:
                        break;
                }
            }

        }
        static Menu menu()
        {
            Console.WriteLine("1)Agergar");
            Console.WriteLine("2)Mostrar");
            Console.WriteLine("3)Exportar");
            Menu opc = (Menu)Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
