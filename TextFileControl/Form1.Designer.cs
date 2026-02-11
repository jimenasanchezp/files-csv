namespace TextFileControl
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
            dataGridView1 = new DataGridView();
            btnLoadFile = new Button();
            btnGuardar = new Button();
            btnEdit = new Button();
            btnEliminarFila = new Button();
            btnNuevoFila = new Button();
            label1 = new Label();
            txtState = new TextBox();
            txtCity = new TextBox();
            label2 = new Label();
            txtYear = new TextBox();
            label3 = new Label();
            txtMonth = new TextBox();
            label4 = new Label();
            txtDay = new TextBox();
            label5 = new Label();
            txtStoreType = new TextBox();
            label6 = new Label();
            txtPricePerKilogram = new TextBox();
            lblPriceperkilogram = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 34);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(897, 515);
            dataGridView1.TabIndex = 0;
            // 
            // btnLoadFile
            // 
            btnLoadFile.Location = new Point(0, -1);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(897, 29);
            btnLoadFile.TabIndex = 1;
            btnLoadFile.Text = "Load File";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(1148, 12);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(147, 29);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(997, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(145, 29);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnEliminarFila
            // 
            btnEliminarFila.Location = new Point(997, 47);
            btnEliminarFila.Name = "btnEliminarFila";
            btnEliminarFila.Size = new Size(298, 29);
            btnEliminarFila.TabIndex = 4;
            btnEliminarFila.Text = "Eliminar fila";
            btnEliminarFila.UseVisualStyleBackColor = true;
            btnEliminarFila.Click += btnEliminarRenglon_Click;
            // 
            // btnNuevoFila
            // 
            btnNuevoFila.Location = new Point(997, 82);
            btnNuevoFila.Name = "btnNuevoFila";
            btnNuevoFila.Size = new Size(298, 29);
            btnNuevoFila.TabIndex = 5;
            btnNuevoFila.Text = "Nueva fila";
            btnNuevoFila.UseVisualStyleBackColor = true;
            btnNuevoFila.Click += btnNuevoRenglon_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(951, 120);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 6;
            label1.Text = "State";
            // 
            // txtState
            // 
            txtState.Location = new Point(951, 143);
            txtState.Name = "txtState";
            txtState.Size = new Size(270, 27);
            txtState.TabIndex = 7;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(951, 198);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(270, 27);
            txtCity.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(951, 175);
            label2.Name = "label2";
            label2.Size = new Size(34, 20);
            label2.TabIndex = 8;
            label2.Text = "City";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(951, 255);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(270, 27);
            txtYear.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(951, 232);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 10;
            label3.Text = "Year";
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(951, 313);
            txtMonth.Name = "txtMonth";
            txtMonth.Size = new Size(270, 27);
            txtMonth.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(951, 290);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 12;
            label4.Text = "Month";
            // 
            // txtDay
            // 
            txtDay.Location = new Point(951, 368);
            txtDay.Name = "txtDay";
            txtDay.Size = new Size(270, 27);
            txtDay.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(951, 345);
            label5.Name = "label5";
            label5.Size = new Size(35, 20);
            label5.TabIndex = 14;
            label5.Text = "Day";
            // 
            // txtStoreType
            // 
            txtStoreType.Location = new Point(951, 426);
            txtStoreType.Name = "txtStoreType";
            txtStoreType.Size = new Size(270, 27);
            txtStoreType.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(951, 403);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 16;
            label6.Text = "Store type";
            // 
            // txtPricePerKilogram
            // 
            txtPricePerKilogram.Location = new Point(951, 496);
            txtPricePerKilogram.Name = "txtPricePerKilogram";
            txtPricePerKilogram.Size = new Size(270, 27);
            txtPricePerKilogram.TabIndex = 19;
            // 
            // lblPriceperkilogram
            // 
            lblPriceperkilogram.AutoSize = true;
            lblPriceperkilogram.Location = new Point(951, 473);
            lblPriceperkilogram.Name = "lblPriceperkilogram";
            lblPriceperkilogram.Size = new Size(130, 20);
            lblPriceperkilogram.TabIndex = 18;
            lblPriceperkilogram.Text = "Price per kilogram";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1402, 570);
            Controls.Add(txtPricePerKilogram);
            Controls.Add(lblPriceperkilogram);
            Controls.Add(txtStoreType);
            Controls.Add(label6);
            Controls.Add(txtDay);
            Controls.Add(label5);
            Controls.Add(txtMonth);
            Controls.Add(label4);
            Controls.Add(txtYear);
            Controls.Add(label3);
            Controls.Add(txtCity);
            Controls.Add(label2);
            Controls.Add(txtState);
            Controls.Add(label1);
            Controls.Add(btnNuevoFila);
            Controls.Add(btnEliminarFila);
            Controls.Add(btnEdit);
            Controls.Add(btnGuardar);
            Controls.Add(btnLoadFile);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
    private Button btnLoadFile;
        private Button btnGuardar;
        private Button btnEdit;
        private Button btnEliminarFila;
        private Button btnNuevoFila;
        private Label label1;
        private TextBox txtState;
        private TextBox txtCity;
        private Label label2;
        private TextBox txtYear;
        private Label label3;
        private TextBox txtMonth;
        private Label label4;
        private TextBox txtDay;
        private Label label5;
        private TextBox txtStoreType;
        private Label label6;
        private TextBox txtPricePerKilogram;
        private Label lblPriceperkilogram;
    }
}
