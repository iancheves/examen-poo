using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    internal class Ingresante : Alumno
    {
        public override int Beneficio() => 10;
        public override string TipoAlumno => "Ingresante";
        public override string ToString() => TipoAlumno;
    }
}
