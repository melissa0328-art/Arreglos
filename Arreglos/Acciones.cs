using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    class Acciones
    {
        Libros b = new Libros();
        Libros[] arreglolibros;

        public void AgregarLibro()
        {
            Console.WriteLine("cuantos libros deseas agregar");
            int num = Convert.ToInt32(Console.ReadLine());
            arreglolibros = new Libros[num];
            for(int i = 0; i < arreglolibros.Length; i++)
            {
                Console.WriteLine("Nombre:");
                b.Nombre = Console.ReadLine();
                Console.WriteLine("Autor:");
                b.Autor = Console.ReadLine();
                Console.WriteLine("ISBN:");
                b.ISBN = Console.ReadLine();
                Console.WriteLine("Paginas:");
                b.Paginas = Convert.ToInt32(Console.ReadLine());

                arreglolibros[i] = new Libros(b.Nombre, b.Autor, b.ISBN, b.Paginas);
            }
        }
        

}
