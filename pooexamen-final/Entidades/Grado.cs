using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    internal class Grado : Alumno
    {
        public override int Beneficio() => 5;
        public override string TipoAlumno => "Grado";
        public override string ToString() => TipoAlumno;
    }
}
