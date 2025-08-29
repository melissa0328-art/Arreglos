using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    class Libros
    {
        public Libros() { }
        public Libros(string nombre, string autor, string iSBN, int paginas)
        {
            Nombre = nombre;
            Autor = autor;
            ISBN = iSBN;
            Paginas = paginas;
        }

        public string Nombre { get; set; }
        public string Autor { get; set; }

        public string ISBN { get; set; }
        public int Paginas { get; set; }

    }
}
