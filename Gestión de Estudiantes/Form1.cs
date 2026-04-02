namespace Gestión_de_Estudiantes
{
    public partial class Form1 : Form
    {
        // Variable de referencia al objeto
        Estudiate unEstudiante;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            // Validación simple
            if (string.IsNullOrEmpty(txtNombre.Text)) return;

            // Paso de parámetros mediante argumentos tomados del Form
            unEstudiante = new Estudiate(txtNombre.Text, (int)numEdad.Value, txtCarrera.Text);

            rtbLog.AppendText($"[{DateTime.Now.ToShortTimeString()}] Objeto instanciado con éxito.\n");
            lblEstado.Text = "Estado: Objeto Vivo en Memoria";
            lblEstado.ForeColor = Color.Green;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Para que el destructor actúe, debemos perder la referencia
            unEstudiante = null;

            // Forzamos al recolector de basura (Solo para fines educativos)
            GC.Collect();
            GC.WaitForPendingFinalizers();

            rtbLog.AppendText($"[{DateTime.Now.ToShortTimeString()}] Referencia anulada y GC invocado.\n");
            lblEstado.Text = "Estado: Objeto Eliminado";
            lblEstado.ForeColor = Color.Red;
        }
    }

}
