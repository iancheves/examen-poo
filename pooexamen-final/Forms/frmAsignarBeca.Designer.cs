namespace pooexamen_final.Forms
{
    partial class frmAsignarBeca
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
            label4 = new Label();
            txtImporte = new TextBox();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            btnCrearBeca = new Button();
            label2 = new Label();
            txtCodigo = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(43, 214);
            label4.Name = "label4";
            label4.Size = new Size(151, 19);
            label4.TabIndex = 24;
            label4.Text = "Ingrese el importe:";
            // 
            // txtImporte
            // 
            txtImporte.Location = new Point(43, 236);
            txtImporte.Name = "txtImporte";
            txtImporte.Size = new Size(282, 23);
            txtImporte.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(43, 149);
            label3.Name = "label3";
            label3.Size = new Size(264, 19);
            label3.TabIndex = 22;
            label3.Text = "Ingrese la fecha de otorgamiento:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(43, 171);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(282, 23);
            dateTimePicker1.TabIndex = 21;
            // 
            // btnCrearBeca
            // 
            btnCrearBeca.BackColor = Color.FromArgb(64, 64, 64);
            btnCrearBeca.Font = new Font("Arial", 11.75F, FontStyle.Bold);
            btnCrearBeca.ForeColor = Color.White;
            btnCrearBeca.Location = new Point(43, 286);
            btnCrearBeca.Name = "btnCrearBeca";
            btnCrearBeca.Size = new Size(282, 42);
            btnCrearBeca.TabIndex = 18;
            btnCrearBeca.Text = "Crear Beca";
            btnCrearBeca.UseVisualStyleBackColor = false;
            btnCrearBeca.Click += btnCrearBeca_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Arial", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(43, 86);
            label2.Name = "label2";
            label2.Size = new Size(146, 19);
            label2.TabIndex = 20;
            label2.Text = "Ingrese el codigo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(43, 108);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(282, 23);
            txtCodigo.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(64, 64, 64);
            label1.Font = new Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(81, 20);
            label1.Name = "label1";
            label1.Size = new Size(200, 41);
            label1.TabIndex = 19;
            label1.Text = "Crear Beca";
            // 
            // frmAsignarBeca
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(372, 353);
            Controls.Add(label4);
            Controls.Add(txtImporte);
            Controls.Add(label3);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnCrearBeca);
            Controls.Add(label2);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "frmAsignarBeca";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Asignar Beca";
            Load += frmAsignarBeca_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private TextBox txtImporte;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Button btnCrearBeca;
        private Label label2;
        private TextBox txtCodigo;
        private Label label1;
    }
}