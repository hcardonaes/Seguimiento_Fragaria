namespace Seguimiento_Fragaria
{
    partial class ConfiguracionTuya
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblClientId = new Label();
            txtClientId = new TextBox();
            lblClientSecret = new Label();
            txtClientSecret = new TextBox();
            lblDeviceId = new Label();
            txtDeviceId = new TextBox();
            lblRegion = new Label();
            cmbRegion = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnProbar = new Button();
            lblEstado = new Label();
            btnVerCodigos = new Button();
            btnDiagnostico = new Button();
            SuspendLayout();
            // 
            // lblClientId
            // 
            lblClientId.AutoSize = true;
            lblClientId.Location = new Point(12, 15);
            lblClientId.Name = "lblClientId";
            lblClientId.Size = new Size(57, 15);
            lblClientId.TabIndex = 0;
            lblClientId.Text = "Client ID:";
            // 
            // txtClientId
            // 
            txtClientId.Location = new Point(120, 12);
            txtClientId.Name = "txtClientId";
            txtClientId.Size = new Size(350, 23);
            txtClientId.TabIndex = 1;
            // 
            // lblClientSecret
            // 
            lblClientSecret.AutoSize = true;
            lblClientSecret.Location = new Point(12, 50);
            lblClientSecret.Name = "lblClientSecret";
            lblClientSecret.Size = new Size(78, 15);
            lblClientSecret.TabIndex = 2;
            lblClientSecret.Text = "Client Secret:";
            // 
            // txtClientSecret
            // 
            txtClientSecret.Location = new Point(120, 47);
            txtClientSecret.Name = "txtClientSecret";
            txtClientSecret.PasswordChar = '*';
            txtClientSecret.Size = new Size(350, 23);
            txtClientSecret.TabIndex = 3;
            // 
            // lblDeviceId
            // 
            lblDeviceId.AutoSize = true;
            lblDeviceId.Location = new Point(12, 85);
            lblDeviceId.Name = "lblDeviceId";
            lblDeviceId.Size = new Size(63, 15);
            lblDeviceId.TabIndex = 4;
            lblDeviceId.Text = "Device ID:";
            // 
            // txtDeviceId
            // 
            txtDeviceId.Location = new Point(120, 82);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.Size = new Size(350, 23);
            txtDeviceId.TabIndex = 5;
            // 
            // lblRegion
            // 
            lblRegion.AutoSize = true;
            lblRegion.Location = new Point(12, 120);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(47, 15);
            lblRegion.TabIndex = 6;
            lblRegion.Text = "Región:";
            // 
            // cmbRegion
            // 
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegion.FormattingEnabled = true;
            cmbRegion.Items.AddRange(new object[] { "EU (Europa)", "US (Estados Unidos)", "CN (China)", "IN (India)" });
            cmbRegion.Location = new Point(120, 117);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(200, 23);
            cmbRegion.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(314, 220);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 30);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(395, 220);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 30);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnProbar
            // 
            btnProbar.Location = new Point(120, 160);
            btnProbar.Name = "btnProbar";
            btnProbar.Size = new Size(100, 30);
            btnProbar.TabIndex = 10;
            btnProbar.Text = "Probar";
            btnProbar.UseVisualStyleBackColor = true;
            btnProbar.Click += btnProbar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(230, 168);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(0, 15);
            lblEstado.TabIndex = 11;
            // 
            // btnVerCodigos
            // 
            btnVerCodigos.Location = new Point(120, 196);
            btnVerCodigos.Name = "btnVerCodigos";
            btnVerCodigos.Size = new Size(150, 30);
            btnVerCodigos.TabIndex = 12;
            btnVerCodigos.Text = "Ver códigos dispositivo";
            btnVerCodigos.UseVisualStyleBackColor = true;
            btnVerCodigos.Click += btnVerCodigos_Click;
            // 
            // btnDiagnostico
            // 
            btnDiagnostico.Location = new Point(280, 196);
            btnDiagnostico.Name = "btnDiagnostico";
            btnDiagnostico.Size = new Size(190, 30);
            btnDiagnostico.TabIndex = 13;
            btnDiagnostico.Text = "🔬 Diagnóstico sensores";
            btnDiagnostico.UseVisualStyleBackColor = true;
            btnDiagnostico.Click += btnDiagnostico_Click;
            // 
            // ConfiguracionTuya
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 261);
            Controls.Add(btnDiagnostico);
            Controls.Add(btnVerCodigos);
            Controls.Add(lblEstado);
            Controls.Add(btnProbar);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbRegion);
            Controls.Add(lblRegion);
            Controls.Add(txtDeviceId);
            Controls.Add(lblDeviceId);
            Controls.Add(txtClientSecret);
            Controls.Add(lblClientSecret);
            Controls.Add(txtClientId);
            Controls.Add(lblClientId);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfiguracionTuya";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración Tuya";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblClientId;
        private TextBox txtClientId;
        private Label lblClientSecret;
        private TextBox txtClientSecret;
        private Label lblDeviceId;
        private TextBox txtDeviceId;
        private Label lblRegion;
        private ComboBox cmbRegion;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnProbar;
        private Label lblEstado;
        private Button btnVerCodigos;
        private Button btnDiagnostico;
    }
}
