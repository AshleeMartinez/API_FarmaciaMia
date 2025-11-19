namespace FarmaciaMia_.Views
{
    partial class MedicamentoForm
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
            dgvMedicamentos = new DataGridView();
            txtDescripcion = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).BeginInit();
            SuspendLayout();
            // 
            // dgvMedicamentos
            // 
            dgvMedicamentos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedicamentos.Location = new Point(493, 50);
            dgvMedicamentos.Name = "dgvMedicamentos";
            dgvMedicamentos.RowHeadersWidth = 51;
            dgvMedicamentos.Size = new Size(436, 238);
            dgvMedicamentos.TabIndex = 1;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(164, 150);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(188, 27);
            txtDescripcion.TabIndex = 21;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(164, 204);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(188, 27);
            txtPrecio.TabIndex = 20;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(164, 261);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(188, 27);
            txtStock.TabIndex = 19;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(164, 105);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(188, 27);
            txtNombre.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(80, 261);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 17;
            label5.Text = "Stock";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 195);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 16;
            label4.Text = "Precio";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 153);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 15;
            label3.Text = "Descripcion";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 108);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 14;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 50);
            label1.Name = "label1";
            label1.Size = new Size(169, 20);
            label1.TabIndex = 13;
            label1.Text = "Datos del Medicamento";
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(643, 317);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(140, 67);
            btnActualizar.TabIndex = 24;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(789, 317);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 67);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(493, 317);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(140, 67);
            btnAgregar.TabIndex = 22;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // MedicamentoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 502);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(txtDescripcion);
            Controls.Add(txtPrecio);
            Controls.Add(txtStock);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvMedicamentos);
            Name = "MedicamentoForm";
            Text = "MedicamentoForm";
            ((System.ComponentModel.ISupportInitialize)dgvMedicamentos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMedicamentos;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private TextBox txtNombre;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnAgregar;
    }
}