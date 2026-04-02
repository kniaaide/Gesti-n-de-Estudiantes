namespace Gestión_de_Estudiantes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblEdad = new System.Windows.Forms.Label();
            this.numEdad = new System.Windows.Forms.NumericUpDown();
            this.lblCarrera = new System.Windows.Forms.Label();
            this.txtCarrera = new System.Windows.Forms.TextBox();
            this.btnCrear = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.lblLog = new System.Windows.Forms.Label();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEdad)).BeginInit();
            this.SuspendLayout();

            // GroupBox: Contenedor de inputs
            this.grpDatos.Controls.Add(this.txtCarrera);
            this.grpDatos.Controls.Add(this.lblCarrera);
            this.grpDatos.Controls.Add(this.numEdad);
            this.grpDatos.Controls.Add(this.lblEdad);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Location = new System.Drawing.Point(12, 12);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(260, 160);
            this.grpDatos.TabIndex = 0;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del Estudiante (Parámetros)";

            // Label Nombre
            this.lblNombre.Location = new System.Drawing.Point(15, 30);
            this.lblNombre.Text = "Nombre:";

            // TextBox Nombre
            this.txtNombre.Location = new System.Drawing.Point(100, 27);
            this.txtNombre.Size = new System.Drawing.Size(140, 20);

            // Label Edad
            this.lblEdad.Location = new System.Drawing.Point(15, 70);
            this.lblEdad.Text = "Edad:";

            // NumericUpDown Edad
            this.numEdad.Location = new System.Drawing.Point(100, 68);
            this.numEdad.Size = new System.Drawing.Size(60, 20);

            // Label Carrera
            this.lblCarrera.Location = new System.Drawing.Point(15, 110);
            this.lblCarrera.Text = "Carrera:";

            // TextBox Carrera
            this.txtCarrera.Location = new System.Drawing.Point(100, 107);
            this.txtCarrera.Size = new System.Drawing.Size(140, 20);

            // Botón Crear
            this.btnCrear.BackColor = System.Drawing.Color.LightGreen;
            this.btnCrear.Location = new System.Drawing.Point(12, 185);
            this.btnCrear.Size = new System.Drawing.Size(125, 40);
            this.btnCrear.Text = "Instanciar Objeto (Constructor)";
            this.btnCrear.UseVisualStyleBackColor = false;
            this.btnCrear.Click += new System.EventHandler(this.btnCrear_Click);

            // Botón Eliminar
            this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
            this.btnEliminar.Location = new System.Drawing.Point(147, 185);
            this.btnEliminar.Size = new System.Drawing.Size(125, 40);
            this.btnEliminar.Text = "Destruir Objeto (Null + GC)";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // Label de Estado
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstado.Location = new System.Drawing.Point(12, 235);
            this.lblEstado.Size = new System.Drawing.Size(260, 25);
            this.lblEstado.Text = "Estado: Sin Objeto";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Label Log
            this.lblLog.Location = new System.Drawing.Point(290, 12);
            this.lblLog.Text = "Reporte de actividad interna:";

            // RichTextBox (Log)
            this.rtbLog.BackColor = System.Drawing.Color.Black;
            this.rtbLog.ForeColor = System.Drawing.Color.Lime;
            this.rtbLog.Location = new System.Drawing.Point(290, 30);
            this.rtbLog.Size = new System.Drawing.Size(300, 230);
            this.rtbLog.Text = "";

            // Form Principal
            this.ClientSize = new System.Drawing.Size(610, 280);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCrear);
            this.Controls.Add(this.grpDatos);
            this.Name = "Form1";
            this.Text = "Laboratorio de POO: Ciclo de Vida";
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEdad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown numEdad;
        private System.Windows.Forms.Label lblCarrera;
        private System.Windows.Forms.TextBox txtCarrera;
        private System.Windows.Forms.Button btnCrear;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Label lblLog;
    }
}
