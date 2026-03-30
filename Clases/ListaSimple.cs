using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        //Datos que vamos a guardar
        public NODO primero = null;

        public void Insertar(string d)
        {
            //1.crear nuevo nodo 
            NODO nuevo = new NODO();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                //ubicar al ultimo
                NODO temp = primero;

                while (temp.sig != null)
                {
                    temp = temp.sig;

                }
                temp.sig = nuevo;
            }
        }

        public void mostrar()
        {
            NODO temp = primero;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }

        }
        public void buscar(string busqueda)
        {
            NODO temp = primero;
            while (temp != null)
            {
                if (temp.dato.ToLower() == busqueda.ToLower())
                {
                    Console.WriteLine("ELEMENTo ENCONTRADO");
                    return;
                }
                temp = temp.sig;

            }
            Console.WriteLine("ELEMENTO NO ENCONTRADO");

        }
        public void eliminar(string busqueda)
        {
            NODO temp = primero;
            NODO Ant = null;
            while (temp != null)
            {
                if (temp.dato.ToLower() == busqueda.ToLower())
                {
                    //eliminar(descolar)
                    if(Ant == null)//primero==temp
                    {
                        primero = temp.sig;
                    
                    }else
                    {
                        Ant.sig = temp.sig; 

                    }
                    
                    return;
                }
                temp = temp.sig;

            }
            Ant = temp;
            temp = temp.sig;
            Console.WriteLine("ELEMENTO NO ENCONTRADO");

        }
    }
}
