namespace ManteHosGUI.Forms
{
    partial class CloseWorkOrder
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();

            // Inicialización de Controles
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();

            // Selección de Orden
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.cmbOrdenes = new System.Windows.Forms.ComboBox();

            // Datos Informativos
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();

            // SECCIÓN AÑADIR MATERIALES
            this.lblSubtituloPiezas = new System.Windows.Forms.Label();
            this.cmbPiezas = new System.Windows.Forms.ComboBox();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAddPart = new System.Windows.Forms.Button();
            // ----

            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            // Definimos columnas manualmente para mostrar precios
            this.colDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();

            this.usedPartsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.manteHosDBDataSet6 = new ManteHosGUI.ManteHosDBDataSet6();
            this.usedPartsTableAdapter = new ManteHosGUI.ManteHosDBDataSet6TableAdapters.UsedPartsTableAdapter();

            this.panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usedPartsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.manteHosDBDataSet6)).BeginInit();
            this.SuspendLayout();

            // 
            // panelCard
            // 
            this.panelCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard.Controls.Add(this.lblTitulo);
            this.panelCard.Controls.Add(this.lblSeleccion);
            this.panelCard.Controls.Add(this.cmbOrdenes);
            this.panelCard.Controls.Add(this.label1);
            this.panelCard.Controls.Add(this.label2);
            this.panelCard.Controls.Add(this.label3);
            this.panelCard.Controls.Add(this.label5);
            this.panelCard.Controls.Add(this.label4);
            this.panelCard.Controls.Add(this.label6);

            // Nuevos Controles
            this.panelCard.Controls.Add(this.lblSubtituloPiezas);
            this.panelCard.Controls.Add(this.cmbPiezas);
            this.panelCard.Controls.Add(this.numCantidad);
            this.panelCard.Controls.Add(this.btnAddPart);

            this.panelCard.Controls.Add(this.dataGridView1);
            this.panelCard.Controls.Add(this.label7);
            this.panelCard.Controls.Add(this.label8);
            this.panelCard.Controls.Add(this.button2);
            this.panelCard.Controls.Add(this.button1);
            this.panelCard.Location = new System.Drawing.Point(100, 20);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(600, 560); // Un poco más ancho y alto
            this.panelCard.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTitulo.Location = new System.Drawing.Point(170, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(262, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Cerrar Orden de Trabajo";

            // lblSeleccion
            this.lblSeleccion.AutoSize = true;
            this.lblSeleccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeleccion.ForeColor = System.Drawing.Color.DimGray;
            this.lblSeleccion.Location = new System.Drawing.Point(40, 65);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.Text = "Seleccionar Orden:";

            // cmbOrdenes
            this.cmbOrdenes.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbOrdenes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrdenes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOrdenes.Location = new System.Drawing.Point(180, 62);
            this.cmbOrdenes.Name = "cmbOrdenes";
            this.cmbOrdenes.Size = new System.Drawing.Size(370, 25);
            this.cmbOrdenes.TabIndex = 1;
            this.cmbOrdenes.SelectedIndexChanged += new System.EventHandler(this.cmbOrdenes_SelectedIndexChanged);

            // Labels Info (Bajados un poco)
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(40, 105);
            this.label1.Text = "Incidencia:";

            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.Location = new System.Drawing.Point(140, 105);
            this.label2.Text = "-";

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(40, 135);
            this.label3.Text = "Descripción:";

            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.Location = new System.Drawing.Point(140, 135);
            this.label5.Text = "-";

            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(40, 165);
            this.label4.Text = "Fecha Inicio:";

            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.Location = new System.Drawing.Point(140, 165);
            this.label6.Text = "-";

            // --- CONTROLES DE MATERIALES ---

            // Título Sección
            this.lblSubtituloPiezas.AutoSize = true;
            this.lblSubtituloPiezas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtituloPiezas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSubtituloPiezas.Location = new System.Drawing.Point(40, 200);
            this.lblSubtituloPiezas.Name = "lblSubtituloPiezas";
            this.lblSubtituloPiezas.Text = "Añadir Materiales Utilizados:";

            // Combo Piezas
            this.cmbPiezas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPiezas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPiezas.Location = new System.Drawing.Point(44, 225);
            this.cmbPiezas.Name = "cmbPiezas";
            this.cmbPiezas.Size = new System.Drawing.Size(280, 23);
            this.cmbPiezas.TabIndex = 2;

            // Cantidad
            this.numCantidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numCantidad.Location = new System.Drawing.Point(340, 225);
            this.numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(60, 23);
            this.numCantidad.TabIndex = 3;
            this.numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // Botón Añadir
            this.btnAddPart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219))))); // Azul
            this.btnAddPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddPart.ForeColor = System.Drawing.Color.White;
            this.btnAddPart.Location = new System.Drawing.Point(420, 222);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(130, 28);
            this.btnAddPart.TabIndex = 4;
            this.btnAddPart.Text = "Añadir Material";
            this.btnAddPart.UseVisualStyleBackColor = false;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);

            // 
            // dataGridView1 (Tabla)
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 30;
            this.dataGridView1.EnableHeadersVisualStyles = false;

            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDesc,
                this.colCant,
                this.colPrecio,
                this.colTotal
            });
            this.dataGridView1.Location = new System.Drawing.Point(44, 260);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new System.Drawing.Size(506, 150);
            this.dataGridView1.TabIndex = 5;

            // Columnas
            this.colDesc.HeaderText = "Descripción";
            this.colDesc.Name = "colDesc";
            this.colDesc.Width = 200;
            this.colDesc.ReadOnly = true;

            this.colCant.HeaderText = "Cant.";
            this.colCant.Name = "colCant";
            this.colCant.Width = 60;
            this.colCant.ReadOnly = true;

            this.colPrecio.HeaderText = "Precio U.";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.Width = 100;
            this.colPrecio.ReadOnly = true;

            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTotal.ReadOnly = true;

            // label7 (Titulo Coste)
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.label7.Location = new System.Drawing.Point(300, 430);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 20);
            this.label7.Text = "Coste Total:";

            // label8 (Valor Coste)
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.label8.Location = new System.Drawing.Point(430, 430);
            this.label8.Name = "label8";
            this.label8.Text = "0.00 €";

            // button2 (Cerrar)
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(300, 470);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 45);
            this.button2.TabIndex = 6;
            this.button2.Text = "Cerrar Orden";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // button1 (Cancelar)
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(100, 470);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 45);
            this.button1.TabIndex = 7;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            this.usedPartsBindingSource.DataMember = "UsedParts";
            this.usedPartsBindingSource.DataSource = this.manteHosDBDataSet6;
            this.manteHosDBDataSet6.DataSetName = "ManteHosDBDataSet6";
            this.manteHosDBDataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panelCard);
            this.Name = "CloseWorkOrder";
            this.Text = "CloseWorkOrder";
            this.Load += new System.EventHandler(this.CloseWorkOrder_Load);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usedPartsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.manteHosDBDataSet6)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.ComboBox cmbOrdenes;
        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6, label7, label8;
        private System.Windows.Forms.Button button1, button2;

        private System.Windows.Forms.Label lblSubtituloPiezas;
        private System.Windows.Forms.ComboBox cmbPiezas;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnAddPart;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesc, colCant, colPrecio, colTotal;

        private System.Windows.Forms.BindingSource usedPartsBindingSource;
        private ManteHosDBDataSet6 manteHosDBDataSet6;
        private System.Windows.Forms.BindingSource bindingSource1;
        private ManteHosDBDataSet6TableAdapters.UsedPartsTableAdapter usedPartsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
    }
}