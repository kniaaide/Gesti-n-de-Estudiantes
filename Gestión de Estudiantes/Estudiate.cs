using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Estudiantes
{
    internal class Estudiate
    {
        
        private string nombre;
        private int edad;
        private string carrera;
        private DateTime fechaRegistro;

        public Estudiate(string nombre, int edad, string carrera)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.carrera = carrera;
            this.fechaRegistro = DateTime.Now;

            MessageBox.Show($"Constructor invocado: Objeto {nombre} creado.");
        }

        public string ObtenerInfo()
        {
            return $"Alumno: {nombre} | Carrera: {carrera} | Edad: {edad} años.";
        }

       
        Estudiate()
        {
           
            System.Diagnostics.Debug.WriteLine("Destructor invocado: El objeto ha sido eliminado de la memoria.");
        }
    }
}

