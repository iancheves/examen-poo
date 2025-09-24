namespace pooexamen_final.Forms
{
    partial class frmModificarAlumno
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
            btnModificarAlumno = new Button();
            label7 = new Label();
            comboBox1 = new ComboBox();
            label6 = new Label();
            txtCouta = new TextBox();
            txtDni = new TextBox();
            label4 = new Label();
            txtApellido = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            txtLegajo = new TextBox();
            label1 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnModificarAlumno
            // 
            btnModificarAlumno.BackColor = Color.FromArgb(64, 64, 64);
            btnModificarAlumno.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnModificarAlumno.ForeColor = Color.White;
            btnModificarAlumno.Location = new Point(65, 462);
            btnModificarAlumno.Name = "btnModificarAlumno";
            btnModificarAlumno.Size = new Size(282, 42);
            btnModificarAlumno.TabIndex = 34;
            btnModificarAlumno.Text = "Modificar Alumno";
            btnModificarAlumno.UseVisualStyleBackColor = false;
            btnModificarAlumno.Click += btnModificarAlumno_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Font = new Font("Arial", 12F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(64, 64, 64);
            label7.Location = new Point(65, 398);
            label7.Name = "label7";
            label7.Size = new Size(134, 19);
            label7.TabIndex = 40;
            label7.Text = "Tipo de Alumno:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(65, 420);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(282, 23);
            comboBox1.TabIndex = 33;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Arial", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(64, 64, 64);
            label6.Location = new Point(65, 337);
            label6.Name = "label6";
            label6.Size = new Size(139, 19);
            label6.TabIndex = 39;
            label6.Text = "Ingrese la Couta:";
            // 
            // txtCouta
            // 
            txtCouta.Location = new Point(65, 359);
            txtCouta.Name = "txtCouta";
            txtCouta.Size = new Size(282, 23);
            txtCouta.TabIndex = 32;
            // 
            // txtDni
            // 
            txtDni.Location = new Point(65, 297);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(282, 23);
            txtDni.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(65, 212);
            label4.Name = "label4";
            label4.Size = new Size(154, 19);
            label4.TabIndex = 38;
            label4.Text = "Ingrese el Apellido:";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(65, 234);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(282, 23);
            txtApellido.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(65, 145);
            label3.Name = "label3";
            label3.Size = new Size(154, 19);
            label3.TabIndex = 37;
            label3.Text = "Ingrese el Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(65, 167);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(282, 23);
            txtNombre.TabIndex = 29;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(65, 76);
            label2.Name = "label2";
            label2.Size = new Size(145, 19);
            label2.TabIndex = 36;
            label2.Text = "Ingrese el Legajo:";
            // 
            // txtLegajo
            // 
            txtLegajo.Location = new Point(65, 99);
            txtLegajo.Name = "txtLegajo";
            txtLegajo.Size = new Size(282, 23);
            txtLegajo.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(64, 64, 64);
            label1.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(55, 23);
            label1.Name = "label1";
            label1.Size = new Size(304, 41);
            label1.TabIndex = 35;
            label1.Text = "Modificar Alumno";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Arial", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(65, 275);
            label5.Name = "label5";
            label5.Size = new Size(119, 19);
            label5.TabIndex = 41;
            label5.Text = "Ingrese el Dni:";
            // 
            // frmModificarAlumno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 515);
            Controls.Add(label5);
            Controls.Add(btnModificarAlumno);
            Controls.Add(label7);
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(txtCouta);
            Controls.Add(txtDni);
            Controls.Add(label4);
            Controls.Add(txtApellido);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(txtLegajo);
            Controls.Add(label1);
            Name = "frmModificarAlumno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modificar Alumno";
            Load += frmModificarAlumno_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnModificarAlumno;
        private Label label7;
        private ComboBox comboBox1;
        private Label label6;
        private TextBox txtCouta;
        private TextBox txtDni;
        private Label label4;
        private TextBox txtApellido;
        private Label label3;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtLegajo;
        private Label label1;
        private Label label5;
    }
}