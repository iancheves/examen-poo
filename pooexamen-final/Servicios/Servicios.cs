using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using pooexamen_final.Entidades;

namespace pooexamen_final.Servicios
{
    static class Servicios
    {
        #region Validar Dni y Legajo
        public static bool ValidarDni(string dni)
        {
            return dni.Length > 6 && dni.Length < 11;
        }

        public static bool ValidarLegajo(int legajo)
        {
            return legajo > 0;
        }

        public static bool ExisteDni(List<Alumno> lst, string dni)
        {
            return lst.Any(a => a.Dni == dni);
        }

        public static bool ExisteLegajo(List<Alumno> lst, int Legajo)
        {
            return lst.Any(a => a.Legajo == Legajo);
        }

        public static bool ExisteBeca(List<Beca> lst, string codigo)
        {
            return lst.Any(b => b.Codigo == codigo);
        }

        public static double DescuentoPorEstudiante(Alumno alumno)
        {
            double importe;
            if (alumno.Beca == null) importe = alumno.Couta;
            else importe = alumno.Couta - alumno.Beca.Importe;
            if (alumno is Ingresante) return importe * 10 / 100;
            else if (alumno is Grado) return importe * 5 / 100;
            else return importe * 1 / 100;
        }

        public static Alumno ObtenerTipoAlumno(ComboBox comboBox1)
        {
            if (comboBox1.SelectedIndex == 0) return new Ingresante();
            else if (comboBox1.SelectedIndex == 1) return new Grado();
            else return new Posgrado();
        }

        public static double TotalAbonar(Alumno alumno) 
        {
            double importe;
            if (alumno.Beca == null) importe = alumno.Couta - (alumno.Couta * alumno.Beneficio() / 100);
            else importe = alumno.Couta - alumno.Beca.Importe - ((alumno.Couta - alumno.Beca.Importe) * alumno.Beneficio() / 100);

            if (importe < 0) return 0;
            else return importe;
        }

        public static bool ValidarCodigo(string codigo)
        {
            bool resultado = false;
            if (codigo.Length == 4)
            {
                string numeros = codigo.Substring(0, 2);
                string letras = codigo.Substring(2, 2);

                if (Information.IsNumeric(numeros))
                {
                    if (char.IsLetter(letras[0]) && char.IsLetter(letras[1]))
                    {
                        resultado = true;
                    }
                    else MessageBox.Show("Los ultimos dos caracteres deben ser letras.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else MessageBox.Show("Los primeros dos caracteres deben ser numericos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("El codigo ingresado debe ser alfanumerico y contener cuatro caracteres.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return resultado;
        }
        #endregion
    }
}
