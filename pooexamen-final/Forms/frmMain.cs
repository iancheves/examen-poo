using pooexamen_final.Entidades;

namespace pooexamen_final.Forms
{
    public partial class frmMain : Form
    {
        public Universidad universidad;

        public frmMain()
        {
            InitializeComponent();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            universidad = new Universidad();
            foreach (var control in this.Controls)
            {
                if (control is DataGridView)
                {
                    ((DataGridView)control).MultiSelect = false;
                    ((DataGridView)control).ReadOnly = true;
                    ((DataGridView)control).SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
            }
        }

        public void CargarDgvAlumnos()
        {
            dGvAlumnos.Rows.Clear();
            foreach (Alumno alumno in universidad.ListAlumnos)
            {
                dGvAlumnos.Rows.Add(alumno.Legajo, alumno.Nombre, alumno.Apellido, alumno.Dni, "$" + alumno.Couta);
            }
        }

        public void CargarDgvBecas()
        {
            dGvAlumnos_SelectionChanged(null, null);
            dGvBecas.Rows.Clear();
            foreach (Beca beca in universidad.ListBecas) dGvBecas.Rows.Add(beca.Codigo, beca.FechaDeOtorgamiento.ToString(), "$" + beca.Importe);
        }

        Alumno ObtenerAlumno()
        {
            if (dGvAlumnos.Rows.Count > 0)
            {
                int legajo = Convert.ToInt32(dGvAlumnos.SelectedRows[0].Cells[0].Value);
                return universidad.ListAlumnos.Find(a => a.Legajo == legajo);
            }
            else return null;
        }

        Beca ObtenerBeca()
        {
            string codigo = Convert.ToString(dGvBecas.SelectedRows[0].Cells[0].Value);
            return universidad.ListBecas.Find(b => b.Codigo == codigo);
        }
        private void btnAgregarAlumno_Click(object sender, EventArgs e)
        {
            frmAgregarAlumno frm = new frmAgregarAlumno();
            frm.ShowDialog();
        }

        private void btnEliminarAlumno_Click(object sender, EventArgs e)
        {
            if (universidad.ListAlumnos.Count > 0)
            {
                if (dGvAlumnos.SelectedRows.Count > 0)
                {
                    Alumno alumno = ObtenerAlumno();
                    DialogResult resultado = MessageBox.Show($"Desea eliminar al alumno: {alumno.Apellido}, {alumno.Nombre} - {alumno.Legajo} - {alumno.Dni}?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultado == DialogResult.Yes)
                    {
                        universidad.EliminarAlumno(alumno);
                        CargarDgvAlumnos();
                    }
                }
                else MessageBox.Show("Debe seleccionar una fila para eliminarla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("No hay alumnos en la lista para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnModificarAlumno_Click(object sender, EventArgs e)
        {
            if (universidad.ListAlumnos.Count > 0)
            {
                if (dGvAlumnos.SelectedRows.Count > 0)
                {
                    frmModificarAlumno frm = new frmModificarAlumno(ObtenerAlumno());
                    frm.ShowDialog();
                }
                else MessageBox.Show("Debe seleccionar una fila para modificar sus datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("No hay alumnos en la lista para modificar sus datos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnMasInformacion_Click(object sender, EventArgs e)
        {
            if (universidad.ListAlumnos.Count > 0)
            {
                if (dGvAlumnos.SelectedRows.Count > 0)
                {
                    Alumno alumno = ObtenerAlumno();
                    MessageBox.Show($"El importa total a abonar del alumno seleccionado es: ${Servicios.Servicios.TotalAbonar(alumno)}");
                }
                else MessageBox.Show("Debe seleccionar una fila para mostrar su informacion.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("No hay alumnos en la lista para mostrar su informacion.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAsignarBeca_Click(object sender, EventArgs e)
        {
            if (dGvAlumnos.Rows.Count > 0)
            {
                if (dGvAlumnos.SelectedRows.Count > 0)
                {
                    frmAsignarBeca frm = new frmAsignarBeca(ObtenerAlumno());
                    frm.ShowDialog();
                }
                else MessageBox.Show("Debe seleccionar un alumno para asignarle una beca.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else MessageBox.Show("No hay alumnos en la lista para asignarle una beca.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnEliminarBeca_Click(object sender, EventArgs e)
        {
            if (universidad.ListBecas.Count > 0)
            {
                Beca beca = ObtenerBeca();
                DialogResult result = MessageBox.Show($"Desea eliminar la siguiente beca: {beca.Codigo}, {beca.Importe}?", "Confirmar Eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (result == DialogResult.Yes)
                {
                    universidad.EliminarBeca(beca);
                    CargarDgvBecas();
                }
            }
            else MessageBox.Show("La lista no contiene becas para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dGvAlumnos_SelectionChanged(object sender, EventArgs e)
        {
            if (dGvAlumnos.SelectedRows.Count > 0)
            {
                Alumno alumno = ObtenerAlumno();
                if (alumno == null) return;
                dGvAlumnoSeleccionado.Rows.Clear();
                if (alumno.Beca != null) dGvAlumnoSeleccionado.Rows.Add(alumno.Legajo, alumno.Nombre, alumno.Apellido, alumno.Dni, "$" + alumno.Couta, "$" + alumno.Beca.Importe, "$" + Servicios.Servicios.DescuentoPorEstudiante(alumno), "$" + Servicios.Servicios.TotalAbonar(alumno));
                else dGvAlumnoSeleccionado.Rows.Add(alumno.Legajo, alumno.Nombre, alumno.Apellido, alumno.Dni, "$" + alumno.Couta, "N/A", "$" + Servicios.Servicios.DescuentoPorEstudiante(alumno), "$" + Servicios.Servicios.TotalAbonar(alumno));
            }
        }
    }
}
