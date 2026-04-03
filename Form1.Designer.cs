
namespace BaseCRUD20221447
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            textOcupacion = new TextBox();
            textApellido = new TextBox();
            textNombre = new TextBox();
            textCedula = new TextBox();
            textID = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ID = new Label();
            dgvPersonas = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEliminar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(textOcupacion);
            groupBox1.Controls.Add(textApellido);
            groupBox1.Controls.Add(textNombre);
            groupBox1.Controls.Add(textCedula);
            groupBox1.Controls.Add(textID);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(ID);
            groupBox1.Location = new Point(17, 23);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(341, 389);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(176, 326);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 34);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(34, 326);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(136, 34);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(34, 286);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(282, 34);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // textOcupacion
            // 
            textOcupacion.Location = new Point(126, 232);
            textOcupacion.Name = "textOcupacion";
            textOcupacion.Size = new Size(188, 31);
            textOcupacion.TabIndex = 11;
            // 
            // textApellido
            // 
            textApellido.Location = new Point(128, 181);
            textApellido.Name = "textApellido";
            textApellido.Size = new Size(188, 31);
            textApellido.TabIndex = 10;
            textApellido.TextChanged += textOcupacion_TextChanged;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(128, 136);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(188, 31);
            textNombre.TabIndex = 9;
            // 
            // textCedula
            // 
            textCedula.Location = new Point(128, 90);
            textCedula.Name = "textCedula";
            textCedula.Size = new Size(188, 31);
            textCedula.TabIndex = 8;
            // 
            // textID
            // 
            textID.Location = new Point(128, 40);
            textID.Name = "textID";
            textID.Size = new Size(188, 31);
            textID.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 232);
            label5.Name = "label5";
            label5.Size = new Size(97, 25);
            label5.TabIndex = 6;
            label5.Text = "Ocupacion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 181);
            label4.Name = "label4";
            label4.Size = new Size(86, 25);
            label4.TabIndex = 5;
            label4.Text = "Apellidos";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 139);
            label3.Name = "label3";
            label3.Size = new Size(78, 25);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 90);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 3;
            label2.Text = "Cedula";
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(23, 40);
            ID.Name = "ID";
            ID.Size = new Size(30, 25);
            ID.TabIndex = 2;
            ID.Text = "ID";
            // 
            // dgvPersonas
            // 
            dgvPersonas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonas.Location = new Point(364, 23);
            dgvPersonas.Name = "dgvPersonas";
            dgvPersonas.RowHeadersWidth = 62;
            dgvPersonas.Size = new Size(638, 389);
            dgvPersonas.TabIndex = 1;
            dgvPersonas.CellContentClick += dataGridView1_CellContentClick;
            dgvPersonas.CellMouseClick += dgvPersonas_CellMouseClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1014, 426);
            Controls.Add(dgvPersonas);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvPersonas;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label ID;
        private TextBox textOcupacion;
        private TextBox textApellido;
        private TextBox textNombre;
        private TextBox textCedula;
        private TextBox textID;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnGuardar;
    }
}
