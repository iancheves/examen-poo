using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    internal class Posgrado : Alumno
    {
        public override int Beneficio() => 1;
        public override string TipoAlumno => "Posgrado";
        public override string ToString() => TipoAlumno;
    }
}
