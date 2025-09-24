using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pooexamen_final.Entidades;
using pooexamen_final.Servicios;

namespace pooexamen_final.Forms
{
    public partial class frmAgregarAlumno : Form
    {
        frmMain frmMain = Application.OpenForms["frmMain"] as frmMain;
        public frmAgregarAlumno()
        {
            InitializeComponent();
        }

        private void frmAgregarAlumno_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add(new Ingresante());
            comboBox1.Items.Add(new Grado());
            comboBox1.Items.Add(new Posgrado());
            comboBox1.SelectedIndex = 0;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        void ClearTextBox()
        {
            foreach (var control in this.Controls)
            {
                if (control is TextBox) ((TextBox)control).Clear();  
            }
        }

        private void btnAgregarAlumno_Click(object sender, EventArgs e)
        {
            double couta;
            int legajo;
            try
            {
                if (!string.IsNullOrWhiteSpace(txtLegajo.Text) && !string.IsNullOrWhiteSpace(txtNombre.Text) && !string.IsNullOrWhiteSpace(txtApellido.Text) && !string.IsNullOrWhiteSpace(txtDni.Text) && !string.IsNullOrWhiteSpace(txtCouta.Text))
                {
                    if (Servicios.Servicios.ValidarDni(txtDni.Text))
                    {
                        couta = Convert.ToDouble(txtCouta.Text);
                        if (couta > 0)
                        {
                            legajo = Convert.ToInt32(txtLegajo.Text);
                            if (Servicios.Servicios.ValidarLegajo(legajo))
                            {
                                if (!Servicios.Servicios.ExisteDni(frmMain.universidad.ListAlumnos, txtDni.Text))
                                {
                                    if (!Servicios.Servicios.ExisteLegajo(frmMain.universidad.ListAlumnos, legajo))
                                    {
                                        Alumno alumno = Servicios.Servicios.ObtenerTipoAlumno(comboBox1);
                                        alumno.Legajo = legajo;
                                        alumno.Nombre = txtNombre.Text;
                                        alumno.Apellido = txtApellido.Text;
                                        alumno.Dni = txtDni.Text;
                                        alumno.Couta = couta;
                                        frmMain.universidad.AgregarAlumno(alumno.CloneTipado);
                                        frmMain.CargarDgvAlumnos();
                                        ClearTextBox();
                                    }
                                    else MessageBox.Show("El legajo ingresado ya se encuentra registrado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else MessageBox.Show("El dni ingresado ya se encuentra registrado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else MessageBox.Show("El legajo ingresado debe ser mayor a cero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        } 
                        else MessageBox.Show("La couta ingresada debe ser mayor a cero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else MessageBox.Show("El dni ingresado es incorrecto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else MessageBox.Show("Debe completar todos los datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
