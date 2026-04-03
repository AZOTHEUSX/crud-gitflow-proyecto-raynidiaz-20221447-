namespace BaseCRUD20221447
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Clases.CPersonas objetoPersonas = new Clases.CPersonas();
            objetoPersonas.mostrarPersonas(dgvPersonas);
            textID.Enabled = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Clases.CPersonas objetoPersonas = new Clases.CPersonas();
            objetoPersonas.modificarPersonas( textID, textCedula, textNombre, textApellido, textOcupacion);
            objetoPersonas.mostrarPersonas(dgvPersonas);
            textID.Text = "";
            textCedula.Text = "";
            textNombre.Text = "";
            textApellido.Text = "";
            textOcupacion.Text = "";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Clases.CPersonas objetoPersonas = new Clases.CPersonas();
            objetoPersonas.eliminarPersonas(textID);
            objetoPersonas.mostrarPersonas(dgvPersonas);
            textID.Text = "";
            textCedula.Text = "";
            textNombre.Text = "";
            textApellido.Text = "";
            textOcupacion.Text = "";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Clases.CPersonas objetoPersonas = new Clases.CPersonas();
            objetoPersonas.guardarPersonas(textCedula, textNombre, textApellido, textOcupacion);
            objetoPersonas.mostrarPersonas(dgvPersonas);
            textID.Text = "";
            textCedula.Text = "";
            textNombre.Text = "";
            textApellido.Text = "";
            textOcupacion.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textOcupacion_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvPersonas_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Clases.CPersonas objetoPersonas = new Clases.CPersonas();
            objetoPersonas.seleccionarPersonas(dgvPersonas, textID, textCedula, textNombre, textApellido, textOcupacion);
        }
    }
}
