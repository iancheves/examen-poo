using pooexamen_final.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pooexamen_final.Forms
{
    public partial class frmAsignarBeca : Form
    {
        frmMain frmMain = Application.OpenForms["frmMain"] as frmMain;

        Alumno alumno;
        public frmAsignarBeca(Alumno alumno)
        {
            this.alumno = alumno;
            InitializeComponent();
        }
        private void frmAsignarBeca_Load(object sender, EventArgs e)
        {

        }

        private void btnCrearBeca_Click(object sender, EventArgs e)
        {
            try
            {
                if (alumno.Beca == null)
                {
                    if (!string.IsNullOrEmpty(txtCodigo.Text) && !string.IsNullOrEmpty(txtImporte.Text))
                    {
                        if (Servicios.Servicios.ValidarCodigo(txtCodigo.Text.ToUpper()))
                        {
                            if (!Servicios.Servicios.ExisteBeca(frmMain.universidad.ListBecas, txtCodigo.Text))
                            {
                                double importe = Convert.ToDouble(txtImporte.Text);
                                if (importe > 0)
                                {
                                    if (alumno.Couta >= importe)
                                    {
                                        Beca beca = new Beca();
                                        beca.Codigo = txtCodigo.Text.ToUpper();
                                        beca.Importe = importe;
                                        beca.FechaDeOtorgamiento = Convert.ToDateTime(dateTimePicker1.Value);
                                        beca.Alumno = alumno;
                                        alumno.Beca = beca;
                                        frmMain.universidad.ListBecas.Add(beca);
                                        frmMain.CargarDgvBecas();
                                        this.Close();
                                    }
                                    else MessageBox.Show($"El importe({importe}) ingresado no puede ser mayor a la couta ({alumno.Couta}) del alumno.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else MessageBox.Show("El importe ingresado debe ser mayor a cero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else MessageBox.Show("Ya se encuentra registrado ese codigo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else MessageBox.Show("Debe completar todos los datos.");
                }
                else MessageBox.Show("El alumno seleccionado ya tien una beca asignada.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

    }
}
