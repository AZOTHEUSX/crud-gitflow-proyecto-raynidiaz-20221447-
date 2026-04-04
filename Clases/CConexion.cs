using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseCRUD20221447.Clases
{
    internal class CConexion
    {
        SqlConnection conex = new SqlConnection ();
        static String servidor = "localhost";
        static String bd = "registroDB";
        static String usuario = "root3";
        static String clave = "root3";
        static String puerto = "1433";
        String cadenaConexion = "Data Source=" + servidor + "," + puerto + ";" + "user id=" + usuario + ";" + "password=" + clave + ";" + "Initial Catalog=" + bd + ";" + "Persist Security info = true";
        public SqlConnection establecerConexion()
        {
            try
            {
                conex.ConnectionString = cadenaConexion;
                conex.Open ();
                //MessageBox.Show("Se conecto correctamente a la base de datos");
            }
            catch (Exception ex) 
            {
                MessageBox.Show("No se conecto correctamente a la base de datos, error: "+ ex.ToString());
            }
            return conex;
        }
        public void cerrarConexion() 
        {
            conex.Close();
        }
        public void validacion()
        {

        public void usuarios()
        {
          
        public void login()
        {
            
        }
    }
}
