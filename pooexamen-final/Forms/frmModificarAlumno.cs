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
    public partial class frmModificarAlumno : Form
    {
        Alumno alumnoSeleccionado;
        frmMain frmMain = Application.OpenForms["frmMain"] as frmMain;

        public frmModificarAlumno(Alumno alumno)
        {
            alumnoSeleccionado = alumno;
            InitializeComponent();
            comboBox1.Items.Add(new Ingresante());
            comboBox1.Items.Add(new Grado());
            comboBox1.Items.Add(new Posgrado());
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            if (alumno is Ingresante) comboBox1.SelectedIndex = 0;
            else if (alumno is Grado) comboBox1.SelectedIndex = 1;
            else comboBox1.SelectedIndex = 2;
        }
        private void frmModificarAlumno_Load(object sender, EventArgs e)
        {
            txtLegajo.Text = alumnoSeleccionado.Legajo.ToString();
            txtNombre.Text = alumnoSeleccionado.Nombre;
            txtApellido.Text = alumnoSeleccionado.Apellido;
            txtDni.Text = alumnoSeleccionado.Dni;
            txtCouta.Text = alumnoSeleccionado.Couta.ToString();
        }

        private void btnModificarAlumno_Click(object sender, EventArgs e)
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
                                if (!Servicios.Servicios.ExisteDni(frmMain.universidad.ListAlumnos, txtDni.Text) || alumnoSeleccionado.Dni == txtDni.Text)
                                {
                                    if (!Servicios.Servicios.ExisteLegajo(frmMain.universidad.ListAlumnos, legajo) || alumnoSeleccionado.Legajo == legajo)
                                    {
                                        Alumno alumno = Servicios.Servicios.ObtenerTipoAlumno(comboBox1);
                                        alumno.Legajo = legajo;
                                        alumno.Nombre = txtNombre.Text;
                                        alumno.Apellido = txtApellido.Text;
                                        alumno.Dni = txtDni.Text;
                                        alumno.Couta = couta;
                                        if (alumnoSeleccionado.Beca != null) alumno.Beca = alumnoSeleccionado.Beca;
                                        frmMain.universidad.ModificarAlumno(alumno, alumnoSeleccionado.Legajo);
                                        frmMain.CargarDgvAlumnos();
                                        this.Close();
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
