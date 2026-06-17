namespace MaquinaExpendedora_AVVR
{
    partial class frmMaquinaExpendedora
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpVitrina = new GroupBox();
            lblProducto4 = new Label();
            lblProducto3 = new Label();
            lblProducto2 = new Label();
            lblProducto1 = new Label();
            grpCompra = new GroupBox();
            btnComprar = new Button();
            btnAbastecer = new Button();
            lblSeleccion = new Label();
            lblCantidad = new Label();
            cmbProductos = new ComboBox();
            nudCantidad = new NumericUpDown();
            lblStockActual = new Label();
            lblInfoStock = new Label();
            grpVitrina.SuspendLayout();
            grpCompra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
             
            // grpVitrina
            
            grpVitrina.BackColor = Color.OldLace;
            grpVitrina.Controls.Add(lblProducto4);
            grpVitrina.Controls.Add(lblProducto3);
            grpVitrina.Controls.Add(lblProducto2);
            grpVitrina.Controls.Add(lblProducto1);
            grpVitrina.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpVitrina.Location = new Point(12, 17);
            grpVitrina.Margin = new Padding(3, 4, 3, 4);
            grpVitrina.Name = "grpVitrina";
            grpVitrina.Padding = new Padding(3, 4, 3, 4);
            grpVitrina.Size = new Size(450, 250);
            grpVitrina.TabIndex = 0;
            grpVitrina.TabStop = false;
            grpVitrina.Text = "VITRINA DE PRODUCTOS";
            grpVitrina.Enter += grpVitrina_Enter;
            
            // lblProducto4
             
            lblProducto4.AutoSize = true;
            lblProducto4.Font = new Font("Segoe UI", 11F);
            lblProducto4.Location = new Point(15, 175);
            lblProducto4.Name = "lblProducto4";
            lblProducto4.Size = new Size(104, 25);
            lblProducto4.TabIndex = 3;
            lblProducto4.Text = "Producto 4";
           
            // lblProducto3
           
            lblProducto3.AutoSize = true;
            lblProducto3.Font = new Font("Segoe UI", 11F);
            lblProducto3.Location = new Point(15, 131);
            lblProducto3.Name = "lblProducto3";
            lblProducto3.Size = new Size(104, 25);
            lblProducto3.TabIndex = 2;
            lblProducto3.Text = "Producto 3";
             
            // lblProducto2
           
            lblProducto2.AutoSize = true;
            lblProducto2.Font = new Font("Segoe UI", 11F);
            lblProducto2.Location = new Point(15, 88);
            lblProducto2.Name = "lblProducto2";
            lblProducto2.Size = new Size(104, 25);
            lblProducto2.TabIndex = 1;
            lblProducto2.Text = "Producto 2";
           
            // lblProducto1
            
            lblProducto1.AutoSize = true;
            lblProducto1.Font = new Font("Segoe UI", 11F);
            lblProducto1.Location = new Point(15, 44);
            lblProducto1.Name = "lblProducto1";
            lblProducto1.Size = new Size(104, 25);
            lblProducto1.TabIndex = 0;
            lblProducto1.Text = "Producto 1";
            
            // grpCompra
            
            grpCompra.BackColor = Color.LightYellow;
            grpCompra.Controls.Add(btnComprar);
            grpCompra.Controls.Add(btnAbastecer);
            grpCompra.Controls.Add(lblSeleccion);
            grpCompra.Controls.Add(lblCantidad);
            grpCompra.Controls.Add(cmbProductos);
            grpCompra.Controls.Add(nudCantidad);
            grpCompra.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpCompra.Location = new Point(12, 275);
            grpCompra.Margin = new Padding(3, 4, 3, 4);
            grpCompra.Name = "grpCompra";
            grpCompra.Padding = new Padding(3, 4, 3, 4);
            grpCompra.Size = new Size(450, 333);
            grpCompra.TabIndex = 1;
            grpCompra.TabStop = false;
            grpCompra.Text = "COMPRAR PRODUCTO";
            grpCompra.Enter += grpCompra_Enter;
             
            // btnComprar
            
            btnComprar.BackColor = Color.ForestGreen;
            btnComprar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnComprar.ForeColor = Color.White;
            btnComprar.Location = new Point(18, 163);
            btnComprar.Margin = new Padding(3, 4, 3, 4);
            btnComprar.Name = "btnComprar";
            btnComprar.Size = new Size(150, 50);
            btnComprar.TabIndex = 4;
            btnComprar.Text = "COMPRAR";
            btnComprar.UseVisualStyleBackColor = false;
            btnComprar.Click += btnComprar_Click;
           
            // btnAbastecer
            
            btnAbastecer.BackColor = Color.DodgerBlue;
            btnAbastecer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAbastecer.ForeColor = Color.White;
            btnAbastecer.Location = new Point(251, 163);
            btnAbastecer.Margin = new Padding(3, 4, 3, 4);
            btnAbastecer.Name = "btnAbastecer";
            btnAbastecer.Size = new Size(150, 50);
            btnAbastecer.TabIndex = 5;
            btnAbastecer.Text = "ABASTECER";
            btnAbastecer.UseVisualStyleBackColor = false;
            btnAbastecer.Click += btnAbastecer_Click;
             
            // lblSeleccion
            
            lblSeleccion.AutoSize = true;
            lblSeleccion.Font = new Font("Segoe UI", 10F);
            lblSeleccion.Location = new Point(18, 42);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(175, 23);
            lblSeleccion.TabIndex = 6;
            lblSeleccion.Text = "Seleccionar producto:";
             
            // lblCantidad
            
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 10F);
            lblCantidad.Location = new Point(248, 42);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(83, 23);
            lblCantidad.TabIndex = 7;
            lblCantidad.Text = "Cantidad:";
             
            // cmbProductos
            
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.Font = new Font("Segoe UI", 11F);
            cmbProductos.Items.AddRange(new object[] { "Papas Fritas", "Refresco Cola", "Galletas", "Sándwich" });
            cmbProductos.Location = new Point(18, 81);
            cmbProductos.Margin = new Padding(3, 4, 3, 4);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(200, 33);
            cmbProductos.TabIndex = 2;
            cmbProductos.SelectedIndexChanged += cmbProductos_SelectedIndexChanged;
             
            // nudCantidad
             
            nudCantidad.Font = new Font("Segoe UI", 11F);
            nudCantidad.Location = new Point(251, 81);
            nudCantidad.Margin = new Padding(3, 4, 3, 4);
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 32);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
             
            // lblStockActual
           
            lblStockActual.AutoSize = true;
            lblStockActual.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStockActual.ForeColor = Color.DarkBlue;
            lblStockActual.Location = new Point(27, 612);
            lblStockActual.Name = "lblStockActual";
            lblStockActual.Size = new Size(128, 23);
            lblStockActual.TabIndex = 8;
            lblStockActual.Text = "Stock actual: 0";
            lblStockActual.Click += lblStockActual_Click;
            
            // lblInfoStock
             
            lblInfoStock.AutoSize = true;
            lblInfoStock.Font = new Font("Segoe UI", 10F);
            lblInfoStock.Location = new Point(30, 575);
            lblInfoStock.Name = "lblInfoStock";
            lblInfoStock.Size = new Size(0, 23);
            lblInfoStock.TabIndex = 9;
             
            // frmMaquinaExpendedora
             
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cornsilk;
            ClientSize = new Size(562, 688);
            Controls.Add(lblInfoStock);
            Controls.Add(lblStockActual);
            Controls.Add(grpCompra);
            Controls.Add(grpVitrina);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmMaquinaExpendedora";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Máquina Expendedora - AVVR";
            Load += frmMaquinaExpendedora_Load;
            grpVitrina.ResumeLayout(false);
            grpVitrina.PerformLayout();
            grpCompra.ResumeLayout(false);
            grpCompra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpVitrina;
        private System.Windows.Forms.Label lblProducto1;
        private System.Windows.Forms.Label lblProducto2;
        private System.Windows.Forms.Label lblProducto3;
        private System.Windows.Forms.Label lblProducto4;
        private System.Windows.Forms.GroupBox grpCompra;
        private System.Windows.Forms.ComboBox cmbProductos;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Button btnComprar;
        private System.Windows.Forms.Button btnAbastecer;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblStockActual;
        private System.Windows.Forms.Label lblInfoStock;
    }
}