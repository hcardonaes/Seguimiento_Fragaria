namespace Seguimiento_Fragaria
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
            dvgDatos = new DataGridView();
            btnAnalizar = new Button();
            btnAñadirFila = new Button();
            btnAgua = new Button();
            btnFert = new Button();
            btnPH = new Button();
            btnObtenerTuya = new Button();
            btnConfigTuya = new Button();
            btnNuevoCicloET = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgDatos).BeginInit();
            SuspendLayout();
            // 
            // dvgDatos
            // 
            dvgDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgDatos.Location = new Point(12, 12);
            dvgDatos.Name = "dvgDatos";
            dvgDatos.RowHeadersWidth = 86;
            dvgDatos.Size = new Size(2276, 682);
            dvgDatos.TabIndex = 0;
            // 
            // btnAnalizar
            // 
            btnAnalizar.Location = new Point(41, 720);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(150, 46);
            btnAnalizar.TabIndex = 1;
            btnAnalizar.Text = "Analizar";
            btnAnalizar.UseVisualStyleBackColor = true;
            btnAnalizar.Click += btnAnalizar_Click;
            // 
            // btnAñadirFila
            // 
            btnAñadirFila.Location = new Point(197, 720);
            btnAñadirFila.Name = "btnAñadirFila";
            btnAñadirFila.Size = new Size(150, 46);
            btnAñadirFila.TabIndex = 2;
            btnAñadirFila.Text = "Añadir fila";
            btnAñadirFila.UseVisualStyleBackColor = true;
            btnAñadirFila.Click += btnAñadirFila_Click;
            // 
            // btnAgua
            // 
            btnAgua.Location = new Point(365, 720);
            btnAgua.Name = "btnAgua";
            btnAgua.Size = new Size(209, 46);
            btnAgua.TabIndex = 3;
            btnAgua.Text = "Añadir Agua";
            btnAgua.UseVisualStyleBackColor = true;
            btnAgua.Click += btnAgua_Click;
            // 
            // btnFert
            // 
            btnFert.Location = new Point(580, 720);
            btnFert.Name = "btnFert";
            btnFert.Size = new Size(286, 46);
            btnFert.TabIndex = 4;
            btnFert.Text = "Añadir Fertilizante";
            btnFert.UseVisualStyleBackColor = true;
            btnFert.Click += btnFert_Click;
            // 
            // btnPH
            // 
            btnPH.Location = new Point(883, 720);
            btnPH.Name = "btnPH";
            btnPH.Size = new Size(184, 46);
            btnPH.TabIndex = 5;
            btnPH.Text = "pH Down";
            btnPH.UseVisualStyleBackColor = true;
            btnPH.Click += btnPH_Click;
            // 
            // btnObtenerTuya
            // 
            btnObtenerTuya.BackColor = Color.LightSkyBlue;
            btnObtenerTuya.Location = new Point(1093, 720);
            btnObtenerTuya.Name = "btnObtenerTuya";
            btnObtenerTuya.Size = new Size(200, 46);
            btnObtenerTuya.TabIndex = 6;
            btnObtenerTuya.Text = "📡 Obtener de Tuya";
            btnObtenerTuya.UseVisualStyleBackColor = false;
            btnObtenerTuya.Click += btnObtenerTuya_Click;
            // 
            // btnConfigTuya
            // 
            btnConfigTuya.Location = new Point(1313, 720);
            btnConfigTuya.Name = "btnConfigTuya";
            btnConfigTuya.Size = new Size(150, 46);
            btnConfigTuya.TabIndex = 7;
            btnConfigTuya.Text = "⚙ Config Tuya";
            btnConfigTuya.UseVisualStyleBackColor = true;
            btnConfigTuya.Click += btnConfigTuya_Click;
            // 
            // btnNuevoCicloET
            // 
            btnNuevoCicloET.BackColor = Color.PaleGreen;
            btnNuevoCicloET.Location = new Point(1483, 720);
            btnNuevoCicloET.Name = "btnNuevoCicloET";
            btnNuevoCicloET.Size = new Size(220, 46);
            btnNuevoCicloET.TabIndex = 8;
            btnNuevoCicloET.Text = "🌱 Ciclo ET";
            btnNuevoCicloET.UseVisualStyleBackColor = false;
            btnNuevoCicloET.Click += btnNuevoCicloET_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2347, 960);
            Controls.Add(btnNuevoCicloET);
            Controls.Add(btnConfigTuya);
            Controls.Add(btnObtenerTuya);
            Controls.Add(btnPH);
            Controls.Add(btnFert);
            Controls.Add(btnAgua);
            Controls.Add(btnAñadirFila);
            Controls.Add(btnAnalizar);
            Controls.Add(dvgDatos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dvgDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dvgDatos;
        private Button btnAnalizar;
        private Button btnAñadirFila;
        private Button btnAgua;
        private Button btnFert;
        private Button btnPH;
        private Button btnObtenerTuya;
        private Button btnConfigTuya;
        private Button btnNuevoCicloET;
    }
}
