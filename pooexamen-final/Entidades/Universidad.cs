using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    public class Universidad
    {
        #region Atributos
        public List<Alumno> ListAlumnos { get; set; }
        public List<Beca> ListBecas { get; set; }
        #endregion

        #region Constructor
        public Universidad() { ListAlumnos = new List<Alumno>(); ListBecas = new List<Beca>(); }
        #endregion

        #region Metodos
        //Agregar, eliminar y modificar alumno
        public void AgregarAlumno(Alumno alumno) => ListAlumnos.Add(alumno);
        public void EliminarAlumno(Alumno alumno)
        {
            if (alumno.Beca != null) EliminarBeca(alumno.Beca);
            ListAlumnos.Remove(alumno);
        }

        public void ModificarAlumno(Alumno alumno, int legajo)
        {
            int indexof = ListAlumnos.IndexOf(ListAlumnos.Find(a => a.Legajo == legajo));
            ListAlumnos[indexof] = alumno.CloneTipado;
        }

        //Agregar y eliminar beca
        public void AgregarBeca(Beca beca) => ListBecas.Add(beca);
        public void EliminarBeca(Beca beca)
        {
            beca.Alumno.Beca = null;
            ListBecas.Remove(beca);
        }
        #endregion

    }
}
