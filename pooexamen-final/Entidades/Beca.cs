using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pooexamen_final.Entidades
{
    public class Beca
    {
        public Alumno Alumno { get; set; }
        public DateTime FechaDeOtorgamiento { get; set; }
        public double Importe { get; set; }
        public string Codigo { get; set; }
    }
}
