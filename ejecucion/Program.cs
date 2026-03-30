using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //insertar datos 
            ListaSimple ls= new ListaSimple();
            ls.Insertar("Anthony");
            ls.Insertar("Juan");
            ls.Insertar("María");
            ls.Insertar("Carlos"); 
            ls.buscar("Carlos");

            ls.mostrar();
            ls.eliminar("Anthony");
            Console.WriteLine("--------------------");
            ls.mostrar();

           

        }
    }
}
