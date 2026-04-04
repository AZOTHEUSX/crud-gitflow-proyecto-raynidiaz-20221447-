using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaseCRUD20221447.Clases
{
    class CPersonas
    {
        public void mostrarPersonas(DataGridView tablaPersoas)
        {
            CConexion objetoConexion = new CConexion();
            try
            {
                tablaPersoas.DataSource = null;
                SqlDataAdapter adapter = new SqlDataAdapter("select * from personas;", objetoConexion.establecerConexion());
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                tablaPersoas.DataSource = dt;
                objetoConexion.cerrarConexion();
            }
            catch (Exception ex) {
                MessageBox.Show("No se logro mostrar los registros, error: " + ex.ToString());
            }
        }
        //Create
        public void guardarPersonas(TextBox paramCedula, TextBox paramNombre, TextBox paramApellido, TextBox paramOcupacion)
        {
            CConexion objetoConexion = new CConexion();
            try
            {
                String Query = "insert into personas (cedula, nombre,apellido, ocupacion)"+"values('" + paramCedula.Text + "','" + paramNombre.Text + "','" + paramApellido.Text + "','" + paramOcupacion.Text + "');";
                SqlCommand myComando = new SqlCommand(Query, objetoConexion.establecerConexion());
                SqlDataReader myReader;
                myReader = myComando.ExecuteReader();
                while (myReader.Read())
                {
                    
                }
                MessageBox.Show("Se guardo correctamente");
                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se logro mostrar los registros, error: " + ex.ToString);
            }
        }
        //Read
        public void seleccionarPersonas(DataGridView tablaPersoas,TextBox paramCodigo, TextBox paramCedula, TextBox paramNombre, TextBox paramApellido, TextBox paramOcupacion)
        {
            try
            {
                paramCodigo.Text = tablaPersoas.CurrentRow.Cells[0].Value.ToString();
                paramCedula.Text = tablaPersoas.CurrentRow.Cells[1].Value.ToString();
                paramNombre.Text = tablaPersoas.CurrentRow.Cells[2].Value.ToString();
                paramApellido.Text = tablaPersoas.CurrentRow.Cells[3].Value.ToString();
                paramOcupacion.Text = tablaPersoas.CurrentRow.Cells[4].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se logro seleccionar los registros, error: " + ex.ToString);
            }
        }
        //Update
        public void modificarPersonas(TextBox paramCodigo, TextBox paramCedula, TextBox paramNombre, TextBox paramApellido, TextBox paramOcupacion)
        {
            CConexion objetoConexion = new CConexion();
            try
            {
                String Query = "UPDATE personas set personas.cedula = '" + paramCedula.Text + "', personas.nombre = '" + paramNombre.Text + "', personas.apellido = '" + paramApellido.Text + "', personas.ocupacion ='" + paramOcupacion.Text + "'WHERE personas.codigo = '" + paramCodigo.Text + "';";
                SqlCommand myComando = new SqlCommand(Query, objetoConexion.establecerConexion());
                SqlDataReader myReader;
                myReader = myComando.ExecuteReader();
                while (myReader.Read())
                {

                }
                MessageBox.Show("Se modifico correctamente");
                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se logro modificar los registros, error: " + ex.ToString);
            }
        }
        //Delete
        public void eliminarPersonas(TextBox paramCodigo)
        {
            CConexion objetoConexion = new CConexion();
            try
            {
                String Query = "DELETE FROM personas WHERE personas.codigo='" + paramCodigo.Text + "';";
                SqlCommand myComando = new SqlCommand(Query, objetoConexion.establecerConexion());
                SqlDataReader myReader;
                myReader = myComando.ExecuteReader();
                while (myReader.Read())
                {

                }
                MessageBox.Show("Se elimino correctamente");
                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se logro eliminar los registros, error: " + ex.ToString);
            }

            static void dashboard()
            {

            }
        }
        public static void reporte()
        {

        }
    }
}
