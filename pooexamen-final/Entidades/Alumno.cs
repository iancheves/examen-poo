using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    public abstract class Alumno : ICloneable
    {
        public int Legajo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Dni { get; set; }
        public double Couta { get; set; }
        public abstract int Beneficio();
        public abstract string TipoAlumno { get; }
        public Beca Beca { get; set; }
        public Alumno CloneTipado => (Alumno)this.Clone();
        public object Clone()
        {
            Alumno alumno;
            if (this is Ingresante) alumno = new Ingresante();
            else if (this is Grado) alumno = new Grado();
            else alumno = new Posgrado();
            alumno.Legajo = this.Legajo;
            alumno.Couta = this.Couta;
            alumno.Dni = this.Dni;
            alumno.Nombre = this.Nombre;
            alumno.Apellido = this.Apellido;
            if (this.Beca != null) alumno.Beca = this.Beca;

            return alumno;
        }
    }
}
