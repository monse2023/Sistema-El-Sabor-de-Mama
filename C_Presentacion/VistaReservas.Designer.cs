namespace C_Presentacion
{
    partial class VistaReservas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VistaReservas));
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            btnEliminarRe = new Button();
            btnAgregarRe = new Button();
            btnEditarRe = new Button();
            pictureBox9 = new PictureBox();
            tbBusquedaClientes = new TextBox();
            dataGridReserva = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Apellido = new DataGridViewTextBoxColumn();
            Correo = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            btnSalirRe = new Button();
            btnReporteRe = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridReserva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnEliminarRe
            // 
            btnEliminarRe.BackColor = Color.FromArgb(221, 221, 221);
            btnEliminarRe.BackgroundImage = (Image)resources.GetObject("btnEliminarRe.BackgroundImage");
            btnEliminarRe.BackgroundImageLayout = ImageLayout.Stretch;
            btnEliminarRe.FlatStyle = FlatStyle.Flat;
            btnEliminarRe.ForeColor = Color.FromArgb(221, 221, 221);
            btnEliminarRe.Location = new Point(684, 648);
            btnEliminarRe.Name = "btnEliminarRe";
            btnEliminarRe.Size = new Size(163, 69);
            btnEliminarRe.TabIndex = 80;
            btnEliminarRe.UseVisualStyleBackColor = false;
            // 
            // btnAgregarRe
            // 
            btnAgregarRe.BackColor = Color.FromArgb(221, 221, 221);
            btnAgregarRe.BackgroundImage = (Image)resources.GetObject("btnAgregarRe.BackgroundImage");
            btnAgregarRe.BackgroundImageLayout = ImageLayout.Stretch;
            btnAgregarRe.FlatStyle = FlatStyle.Flat;
            btnAgregarRe.ForeColor = Color.Sienna;
            btnAgregarRe.Location = new Point(503, 648);
            btnAgregarRe.Name = "btnAgregarRe";
            btnAgregarRe.Size = new Size(175, 69);
            btnAgregarRe.TabIndex = 81;
            btnAgregarRe.UseVisualStyleBackColor = false;
            // 
            // btnEditarRe
            // 
            btnEditarRe.BackColor = Color.FromArgb(221, 221, 221);
            btnEditarRe.BackgroundImage = (Image)resources.GetObject("btnEditarRe.BackgroundImage");
            btnEditarRe.BackgroundImageLayout = ImageLayout.Stretch;
            btnEditarRe.FlatStyle = FlatStyle.Flat;
            btnEditarRe.ForeColor = Color.FromArgb(221, 221, 221);
            btnEditarRe.Location = new Point(853, 648);
            btnEditarRe.Name = "btnEditarRe";
            btnEditarRe.Size = new Size(168, 69);
            btnEditarRe.TabIndex = 79;
            btnEditarRe.UseVisualStyleBackColor = false;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.Search;
            pictureBox9.Location = new Point(1073, 75);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(44, 42);
            pictureBox9.TabIndex = 84;
            pictureBox9.TabStop = false;
            // 
            // tbBusquedaClientes
            // 
            tbBusquedaClientes.Location = new Point(481, 75);
            tbBusquedaClientes.Multiline = true;
            tbBusquedaClientes.Name = "tbBusquedaClientes";
            tbBusquedaClientes.Size = new Size(586, 43);
            tbBusquedaClientes.TabIndex = 78;
            // 
            // dataGridReserva
            // 
            dataGridViewCellStyle7.BackColor = Color.FromArgb(221, 221, 221);
            dataGridViewCellStyle7.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridReserva.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridReserva.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridReserva.BackgroundColor = Color.FromArgb(221, 221, 221);
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = Color.Black;
            dataGridViewCellStyle8.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.Padding = new Padding(1);
            dataGridViewCellStyle8.SelectionBackColor = Color.Black;
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dataGridReserva.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridReserva.ColumnHeadersHeight = 45;
            dataGridReserva.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridReserva.Columns.AddRange(new DataGridViewColumn[] { Id, Nombre, Apellido, Correo, Telefono });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(221, 221, 221);
            dataGridViewCellStyle9.Font = new Font("Bahnschrift", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Desktop;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dataGridReserva.DefaultCellStyle = dataGridViewCellStyle9;
            dataGridReserva.EnableHeadersVisualStyles = false;
            dataGridReserva.GridColor = Color.FromArgb(128, 64, 0);
            dataGridReserva.Location = new Point(36, 156);
            dataGridReserva.Name = "dataGridReserva";
            dataGridReserva.RowHeadersVisible = false;
            dataGridReserva.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dataGridReserva.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridReserva.Size = new Size(1294, 471);
            dataGridReserva.TabIndex = 82;
            // 
            // Id
            // 
            Id.HeaderText = "ID";
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            // 
            // Apellido
            // 
            Apellido.HeaderText = "Apellido";
            Apellido.Name = "Apellido";
            // 
            // Correo
            // 
            Correo.HeaderText = "Correo";
            Correo.Name = "Correo";
            // 
            // Telefono
            // 
            Telefono.HeaderText = "Teléfono";
            Telefono.Name = "Telefono";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(61, 59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(121, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 85;
            pictureBox1.TabStop = false;
            // 
            // btnSalirRe
            // 
            btnSalirRe.BackColor = Color.Sienna;
            btnSalirRe.BackgroundImage = (Image)resources.GetObject("btnSalirRe.BackgroundImage");
            btnSalirRe.BackgroundImageLayout = ImageLayout.Stretch;
            btnSalirRe.FlatStyle = FlatStyle.Flat;
            btnSalirRe.ForeColor = Color.FromArgb(221, 221, 221);
            btnSalirRe.Location = new Point(36, 648);
            btnSalirRe.Name = "btnSalirRe";
            btnSalirRe.Size = new Size(175, 79);
            btnSalirRe.TabIndex = 86;
            btnSalirRe.UseVisualStyleBackColor = false;
            // 
            // btnReporteRe
            // 
            btnReporteRe.BackColor = Color.FromArgb(221, 221, 221);
            btnReporteRe.BackgroundImage = (Image)resources.GetObject("btnReporteRe.BackgroundImage");
            btnReporteRe.BackgroundImageLayout = ImageLayout.Stretch;
            btnReporteRe.FlatStyle = FlatStyle.Flat;
            btnReporteRe.ForeColor = Color.FromArgb(221, 221, 221);
            btnReporteRe.Location = new Point(1154, 648);
            btnReporteRe.Name = "btnReporteRe";
            btnReporteRe.Size = new Size(176, 69);
            btnReporteRe.TabIndex = 87;
            btnReporteRe.UseVisualStyleBackColor = false;
            // 
            // VistaReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Sienna;
            ClientSize = new Size(1343, 729);
            Controls.Add(btnReporteRe);
            Controls.Add(btnSalirRe);
            Controls.Add(pictureBox1);
            Controls.Add(btnEliminarRe);
            Controls.Add(btnAgregarRe);
            Controls.Add(btnEditarRe);
            Controls.Add(pictureBox9);
            Controls.Add(tbBusquedaClientes);
            Controls.Add(dataGridReserva);
            Name = "VistaReservas";
            Text = "VistaReservas";
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridReserva).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnEliminarRe;
        private Button btnAgregarRe;
        private Button btnEditarRe;
        private PictureBox pictureBox9;
        private TextBox tbBusquedaClientes;
        private DataGridView dataGridReserva;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Apellido;
        private DataGridViewTextBoxColumn Correo;
        private DataGridViewTextBoxColumn Telefono;
        private PictureBox pictureBox1;
        private Button btnSalirRe;
        private Button btnReporteRe;
    }
}