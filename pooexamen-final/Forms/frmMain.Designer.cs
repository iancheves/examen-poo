namespace pooexamen_final.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dGvAlumnos = new DataGridView();
            cLegajo = new DataGridViewTextBoxColumn();
            cNombre = new DataGridViewTextBoxColumn();
            cApellido = new DataGridViewTextBoxColumn();
            cDni = new DataGridViewTextBoxColumn();
            CCouta = new DataGridViewTextBoxColumn();
            label1 = new Label();
            btnAgregarAlumno = new Button();
            btnEliminarAlumno = new Button();
            btnModificarAlumno = new Button();
            btnMasInformacion = new Button();
            btnEliminarBeca = new Button();
            btnAsignarBeca = new Button();
            dGvBecas = new DataGridView();
            cCodigo = new DataGridViewTextBoxColumn();
            cFecha = new DataGridViewTextBoxColumn();
            cImporte = new DataGridViewTextBoxColumn();
            label2 = new Label();
            label3 = new Label();
            dGvAlumnoSeleccionado = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            cImporteCouta = new DataGridViewTextBoxColumn();
            cImporteDeDescuento = new DataGridViewTextBoxColumn();
            cNeto = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dGvAlumnos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dGvBecas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dGvAlumnoSeleccionado).BeginInit();
            SuspendLayout();
            // 
            // dGvAlumnos
            // 
            dGvAlumnos.AllowUserToAddRows = false;
            dGvAlumnos.AllowUserToDeleteRows = false;
            dGvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGvAlumnos.Columns.AddRange(new DataGridViewColumn[] { cLegajo, cNombre, cApellido, cDni, CCouta });
            dGvAlumnos.Location = new Point(12, 60);
            dGvAlumnos.Name = "dGvAlumnos";
            dGvAlumnos.Size = new Size(692, 232);
            dGvAlumnos.TabIndex = 1;
            dGvAlumnos.SelectionChanged += dGvAlumnos_SelectionChanged;
            // 
            // cLegajo
            // 
            cLegajo.Frozen = true;
            cLegajo.HeaderText = "Legajo";
            cLegajo.Name = "cLegajo";
            cLegajo.ReadOnly = true;
            // 
            // cNombre
            // 
            cNombre.Frozen = true;
            cNombre.HeaderText = "Nombre";
            cNombre.Name = "cNombre";
            cNombre.ReadOnly = true;
            cNombre.Width = 150;
            // 
            // cApellido
            // 
            cApellido.Frozen = true;
            cApellido.HeaderText = "Apellido";
            cApellido.Name = "cApellido";
            cApellido.ReadOnly = true;
            cApellido.Width = 160;
            // 
            // cDni
            // 
            cDni.Frozen = true;
            cDni.HeaderText = "Dni";
            cDni.Name = "cDni";
            cDni.ReadOnly = true;
            cDni.Width = 115;
            // 
            // CCouta
            // 
            CCouta.Frozen = true;
            CCouta.HeaderText = "Couta";
            CCouta.Name = "CCouta";
            CCouta.ReadOnly = true;
            CCouta.Width = 127;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(64, 64, 64);
            label1.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 7);
            label1.Name = "label1";
            label1.Size = new Size(161, 41);
            label1.TabIndex = 2;
            label1.Text = "Alumnos";
            // 
            // btnAgregarAlumno
            // 
            btnAgregarAlumno.BackColor = Color.FromArgb(64, 64, 64);
            btnAgregarAlumno.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnAgregarAlumno.ForeColor = Color.White;
            btnAgregarAlumno.Location = new Point(12, 298);
            btnAgregarAlumno.Name = "btnAgregarAlumno";
            btnAgregarAlumno.Size = new Size(172, 42);
            btnAgregarAlumno.TabIndex = 3;
            btnAgregarAlumno.Text = "Agregar Alumno";
            btnAgregarAlumno.UseVisualStyleBackColor = false;
            btnAgregarAlumno.Click += btnAgregarAlumno_Click;
            // 
            // btnEliminarAlumno
            // 
            btnEliminarAlumno.BackColor = Color.FromArgb(64, 64, 64);
            btnEliminarAlumno.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnEliminarAlumno.ForeColor = Color.White;
            btnEliminarAlumno.Location = new Point(190, 298);
            btnEliminarAlumno.Name = "btnEliminarAlumno";
            btnEliminarAlumno.Size = new Size(172, 42);
            btnEliminarAlumno.TabIndex = 4;
            btnEliminarAlumno.Text = "Eliminar Alumno";
            btnEliminarAlumno.UseVisualStyleBackColor = false;
            btnEliminarAlumno.Click += btnEliminarAlumno_Click;
            // 
            // btnModificarAlumno
            // 
            btnModificarAlumno.BackColor = Color.FromArgb(64, 64, 64);
            btnModificarAlumno.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnModificarAlumno.ForeColor = Color.White;
            btnModificarAlumno.Location = new Point(368, 298);
            btnModificarAlumno.Name = "btnModificarAlumno";
            btnModificarAlumno.Size = new Size(172, 42);
            btnModificarAlumno.TabIndex = 5;
            btnModificarAlumno.Text = "Modificar Alumno";
            btnModificarAlumno.UseVisualStyleBackColor = false;
            btnModificarAlumno.Click += btnModificarAlumno_Click;
            // 
            // btnMasInformacion
            // 
            btnMasInformacion.BackColor = Color.FromArgb(64, 64, 64);
            btnMasInformacion.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnMasInformacion.ForeColor = Color.White;
            btnMasInformacion.Location = new Point(546, 298);
            btnMasInformacion.Name = "btnMasInformacion";
            btnMasInformacion.Size = new Size(158, 42);
            btnMasInformacion.TabIndex = 10;
            btnMasInformacion.Text = "Mas Informacion";
            btnMasInformacion.UseVisualStyleBackColor = false;
            btnMasInformacion.Click += btnMasInformacion_Click;
            // 
            // btnEliminarBeca
            // 
            btnEliminarBeca.BackColor = Color.FromArgb(64, 64, 64);
            btnEliminarBeca.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnEliminarBeca.ForeColor = Color.White;
            btnEliminarBeca.Location = new Point(919, 298);
            btnEliminarBeca.Name = "btnEliminarBeca";
            btnEliminarBeca.Size = new Size(158, 42);
            btnEliminarBeca.TabIndex = 14;
            btnEliminarBeca.Text = "Eliminar Beca";
            btnEliminarBeca.UseVisualStyleBackColor = false;
            btnEliminarBeca.Click += btnEliminarBeca_Click;
            // 
            // btnAsignarBeca
            // 
            btnAsignarBeca.BackColor = Color.FromArgb(64, 64, 64);
            btnAsignarBeca.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnAsignarBeca.ForeColor = Color.White;
            btnAsignarBeca.Location = new Point(756, 298);
            btnAsignarBeca.Name = "btnAsignarBeca";
            btnAsignarBeca.Size = new Size(158, 42);
            btnAsignarBeca.TabIndex = 13;
            btnAsignarBeca.Text = "Asignar Beca";
            btnAsignarBeca.UseVisualStyleBackColor = false;
            btnAsignarBeca.Click += btnAsignarBeca_Click;
            // 
            // dGvBecas
            // 
            dGvBecas.AllowUserToAddRows = false;
            dGvBecas.AllowUserToDeleteRows = false;
            dGvBecas.AllowUserToResizeColumns = false;
            dGvBecas.AllowUserToResizeRows = false;
            dGvBecas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGvBecas.Columns.AddRange(new DataGridViewColumn[] { cCodigo, cFecha, cImporte });
            dGvBecas.Location = new Point(756, 60);
            dGvBecas.Name = "dGvBecas";
            dGvBecas.Size = new Size(321, 232);
            dGvBecas.TabIndex = 12;
            // 
            // cCodigo
            // 
            cCodigo.Frozen = true;
            cCodigo.HeaderText = "Codigo";
            cCodigo.Name = "cCodigo";
            cCodigo.ReadOnly = true;
            cCodigo.Width = 70;
            // 
            // cFecha
            // 
            cFecha.Frozen = true;
            cFecha.HeaderText = "Fecha de Otorgamiento";
            cFecha.Name = "cFecha";
            cFecha.ReadOnly = true;
            cFecha.Width = 120;
            // 
            // cImporte
            // 
            cImporte.Frozen = true;
            cImporte.HeaderText = "Importe";
            cImporte.Name = "cImporte";
            cImporte.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(64, 64, 64);
            label2.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(756, 10);
            label2.Name = "label2";
            label2.Size = new Size(118, 41);
            label2.TabIndex = 11;
            label2.Text = "Becas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(64, 64, 64);
            label3.Font = new Font("Arial", 18.25F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 364);
            label3.Name = "label3";
            label3.Size = new Size(271, 30);
            label3.TabIndex = 16;
            label3.Text = "Alumno Seleccionado";
            // 
            // dGvAlumnoSeleccionado
            // 
            dGvAlumnoSeleccionado.AllowUserToAddRows = false;
            dGvAlumnoSeleccionado.AllowUserToDeleteRows = false;
            dGvAlumnoSeleccionado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGvAlumnoSeleccionado.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, cImporteCouta, cImporteDeDescuento, cNeto });
            dGvAlumnoSeleccionado.Location = new Point(12, 397);
            dGvAlumnoSeleccionado.Name = "dGvAlumnoSeleccionado";
            dGvAlumnoSeleccionado.Size = new Size(902, 80);
            dGvAlumnoSeleccionado.TabIndex = 15;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.Frozen = true;
            dataGridViewTextBoxColumn1.HeaderText = "Legajo";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.Frozen = true;
            dataGridViewTextBoxColumn2.HeaderText = "Nombre";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 135;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.Frozen = true;
            dataGridViewTextBoxColumn3.HeaderText = "Apellido";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 140;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.Frozen = true;
            dataGridViewTextBoxColumn4.HeaderText = "Dni";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 115;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.Frozen = true;
            dataGridViewTextBoxColumn5.HeaderText = "Couta";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 75;
            // 
            // cImporteCouta
            // 
            cImporteCouta.Frozen = true;
            cImporteCouta.HeaderText = "Importe de Descuento por Beca";
            cImporteCouta.Name = "cImporteCouta";
            cImporteCouta.ReadOnly = true;
            // 
            // cImporteDeDescuento
            // 
            cImporteDeDescuento.Frozen = true;
            cImporteDeDescuento.HeaderText = "Importe de Descuento por Alumno";
            cImporteDeDescuento.Name = "cImporteDeDescuento";
            cImporteDeDescuento.ReadOnly = true;
            // 
            // cNeto
            // 
            cNeto.Frozen = true;
            cNeto.HeaderText = "Neto a Abonar";
            cNeto.Name = "cNeto";
            cNeto.ReadOnly = true;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 491);
            Controls.Add(label3);
            Controls.Add(dGvAlumnoSeleccionado);
            Controls.Add(btnEliminarBeca);
            Controls.Add(btnAsignarBeca);
            Controls.Add(dGvBecas);
            Controls.Add(label2);
            Controls.Add(btnMasInformacion);
            Controls.Add(btnModificarAlumno);
            Controls.Add(btnEliminarAlumno);
            Controls.Add(btnAgregarAlumno);
            Controls.Add(label1);
            Controls.Add(dGvAlumnos);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestor Alumnos";
            Load += frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)dGvAlumnos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dGvBecas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dGvAlumnoSeleccionado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dGvAlumnos;
        private DataGridViewTextBoxColumn cLegajo;
        private DataGridViewTextBoxColumn cNombre;
        private DataGridViewTextBoxColumn cApellido;
        private DataGridViewTextBoxColumn cDni;
        private DataGridViewTextBoxColumn CCouta;
        private Label label1;
        private Button btnAgregarAlumno;
        private Button btnEliminarAlumno;
        private Button btnModificarAlumno;
        private Button btnMasInformacion;
        private Button btnEliminarBeca;
        private Button btnAsignarBeca;
        private DataGridView dGvBecas;
        private DataGridViewTextBoxColumn cCodigo;
        private DataGridViewTextBoxColumn cFecha;
        private DataGridViewTextBoxColumn cImporte;
        private Label label2;
        private Label label3;
        private DataGridView dGvAlumnoSeleccionado;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn cImporteCouta;
        private DataGridViewTextBoxColumn cImporteDeDescuento;
        private DataGridViewTextBoxColumn cNeto;
    }
}