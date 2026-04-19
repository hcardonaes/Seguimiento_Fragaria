namespace Seguimiento_Fragaria
{
    partial class FormCicloAnalisis
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl     = new System.Windows.Forms.TabControl();
            tabPaso1       = new System.Windows.Forms.TabPage();
            tabPaso2       = new System.Windows.Forms.TabPage();
            lblEC_Inicial  = new System.Windows.Forms.Label();
            nudEC_Inicial  = new System.Windows.Forms.NumericUpDown();
            lblpH_Inicial  = new System.Windows.Forms.Label();
            nudpH_Inicial  = new System.Windows.Forms.NumericUpDown();
            lblVolRef      = new System.Windows.Forms.Label();
            nudVolRef      = new System.Windows.Forms.NumericUpDown();
            lblInfoPaso1   = new System.Windows.Forms.Label();
            lblEC_Antes    = new System.Windows.Forms.Label();
            nudEC_Antes    = new System.Windows.Forms.NumericUpDown();
            lblpH_Antes    = new System.Windows.Forms.Label();
            nudpH_Antes    = new System.Windows.Forms.NumericUpDown();
            lblLitros      = new System.Windows.Forms.Label();
            nudLitros      = new System.Windows.Forms.NumericUpDown();
            lblEC_Final    = new System.Windows.Forms.Label();
            nudEC_Final    = new System.Windows.Forms.NumericUpDown();
            lblpH_Final    = new System.Windows.Forms.Label();
            nudpH_Final    = new System.Windows.Forms.NumericUpDown();
            lblDeltaEC     = new System.Windows.Forms.Label();
            lblDiagnostico = new System.Windows.Forms.Label();
            btnOk          = new System.Windows.Forms.Button();
            btnCancel      = new System.Windows.Forms.Button();

            tabControl.SuspendLayout();
            tabPaso1.SuspendLayout();
            tabPaso2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEC_Inicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Inicial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVolRef).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEC_Antes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Antes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLitros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEC_Final).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Final).BeginInit();
            SuspendLayout();

            // ── tabControl ───────────────────────────────────────────────
            tabControl.Controls.Add(tabPaso1);
            tabControl.Controls.Add(tabPaso2);
            tabControl.Location = new System.Drawing.Point(10, 10);
            tabControl.Size     = new System.Drawing.Size(560, 390);
            tabControl.TabIndex = 0;

            // ── tabPaso1 ─────────────────────────────────────────────────
            tabPaso1.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblEC_Inicial, nudEC_Inicial,
                lblpH_Inicial, nudpH_Inicial,
                lblVolRef,     nudVolRef,
                lblInfoPaso1
            });
            tabPaso1.Text    = "Paso 1 – Inicio del ciclo";
            tabPaso1.Padding = new System.Windows.Forms.Padding(8);

            lblEC_Inicial.AutoSize  = false;
            lblEC_Inicial.Location  = new System.Drawing.Point(12, 28);
            lblEC_Inicial.Size      = new System.Drawing.Size(270, 28);
            lblEC_Inicial.Text      = "EC inicial (mS/cm):";
            lblEC_Inicial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudEC_Inicial.DecimalPlaces = 3;
            nudEC_Inicial.Increment     = 0.01m;
            nudEC_Inicial.Maximum       = 10;
            nudEC_Inicial.Location      = new System.Drawing.Point(290, 28);
            nudEC_Inicial.Size          = new System.Drawing.Size(120, 30);

            lblpH_Inicial.AutoSize  = false;
            lblpH_Inicial.Location  = new System.Drawing.Point(12, 76);
            lblpH_Inicial.Size      = new System.Drawing.Size(270, 28);
            lblpH_Inicial.Text      = "pH inicial:";
            lblpH_Inicial.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudpH_Inicial.DecimalPlaces = 2;
            nudpH_Inicial.Increment     = 0.1m;
            nudpH_Inicial.Maximum       = 14;
            nudpH_Inicial.Location      = new System.Drawing.Point(290, 76);
            nudpH_Inicial.Size          = new System.Drawing.Size(120, 30);

            lblVolRef.AutoSize  = false;
            lblVolRef.Location  = new System.Drawing.Point(12, 124);
            lblVolRef.Size      = new System.Drawing.Size(270, 28);
            lblVolRef.Text      = "Volumen de referencia V₀ (L):";
            lblVolRef.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudVolRef.DecimalPlaces = 1;
            nudVolRef.Increment     = 0.5m;
            nudVolRef.Minimum       = 1;
            nudVolRef.Maximum       = 500;
            nudVolRef.Value         = 50;
            nudVolRef.Location      = new System.Drawing.Point(290, 124);
            nudVolRef.Size          = new System.Drawing.Size(120, 30);

            lblInfoPaso1.AutoSize  = false;
            lblInfoPaso1.Location  = new System.Drawing.Point(12, 185);
            lblInfoPaso1.Size      = new System.Drawing.Size(520, 60);
            lblInfoPaso1.Text      = "Mide y anota EC y pH ANTES de comenzar el período de observación.\r\n" +
                                     "El volumen V₀ es el nivel al que siempre repondrás el agua.";
            lblInfoPaso1.ForeColor = System.Drawing.Color.DimGray;

            // ── tabPaso2 ─────────────────────────────────────────────────
            tabPaso2.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblEC_Antes,  nudEC_Antes,
                lblpH_Antes,  nudpH_Antes,
                lblLitros,    nudLitros,
                lblEC_Final,  nudEC_Final,
                lblpH_Final,  nudpH_Final,
                lblDeltaEC,   lblDiagnostico
            });
            tabPaso2.Text    = "Paso 2 – Cierre y análisis";
            tabPaso2.Padding = new System.Windows.Forms.Padding(8);

            lblEC_Antes.AutoSize  = false;
            lblEC_Antes.Location  = new System.Drawing.Point(12, 22);
            lblEC_Antes.Size      = new System.Drawing.Size(270, 28);
            lblEC_Antes.Text      = "EC ANTES de reponer agua:";
            lblEC_Antes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudEC_Antes.DecimalPlaces = 3;
            nudEC_Antes.Increment     = 0.01m;
            nudEC_Antes.Maximum       = 10;
            nudEC_Antes.Location      = new System.Drawing.Point(290, 22);
            nudEC_Antes.Size          = new System.Drawing.Size(120, 30);

            lblpH_Antes.AutoSize  = false;
            lblpH_Antes.Location  = new System.Drawing.Point(12, 66);
            lblpH_Antes.Size      = new System.Drawing.Size(270, 28);
            lblpH_Antes.Text      = "pH ANTES de reponer:";
            lblpH_Antes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudpH_Antes.DecimalPlaces = 2;
            nudpH_Antes.Increment     = 0.1m;
            nudpH_Antes.Maximum       = 14;
            nudpH_Antes.Location      = new System.Drawing.Point(290, 66);
            nudpH_Antes.Size          = new System.Drawing.Size(120, 30);

            lblLitros.AutoSize  = false;
            lblLitros.Location  = new System.Drawing.Point(12, 110);
            lblLitros.Size      = new System.Drawing.Size(270, 28);
            lblLitros.Text      = "Litros repuestos hasta V₀:";
            lblLitros.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudLitros.DecimalPlaces = 2;
            nudLitros.Increment     = 0.1m;
            nudLitros.Maximum       = 500;
            nudLitros.Location      = new System.Drawing.Point(290, 110);
            nudLitros.Size          = new System.Drawing.Size(120, 30);

            lblEC_Final.AutoSize  = false;
            lblEC_Final.Location  = new System.Drawing.Point(12, 154);
            lblEC_Final.Size      = new System.Drawing.Size(270, 28);
            lblEC_Final.Text      = "EC TRAS estabilización:";
            lblEC_Final.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudEC_Final.DecimalPlaces = 3;
            nudEC_Final.Increment     = 0.01m;
            nudEC_Final.Maximum       = 10;
            nudEC_Final.Location      = new System.Drawing.Point(290, 154);
            nudEC_Final.Size          = new System.Drawing.Size(120, 30);

            lblpH_Final.AutoSize  = false;
            lblpH_Final.Location  = new System.Drawing.Point(12, 198);
            lblpH_Final.Size      = new System.Drawing.Size(270, 28);
            lblpH_Final.Text      = "pH TRAS estabilización:";
            lblpH_Final.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            nudpH_Final.DecimalPlaces = 2;
            nudpH_Final.Increment     = 0.1m;
            nudpH_Final.Maximum       = 14;
            nudpH_Final.Location      = new System.Drawing.Point(290, 198);
            nudpH_Final.Size          = new System.Drawing.Size(120, 30);

            lblDeltaEC.AutoSize  = false;
            lblDeltaEC.Location  = new System.Drawing.Point(12, 248);
            lblDeltaEC.Size      = new System.Drawing.Size(520, 26);
            lblDeltaEC.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            lblDiagnostico.AutoSize = false;
            lblDiagnostico.Location = new System.Drawing.Point(12, 280);
            lblDiagnostico.Size     = new System.Drawing.Size(520, 70);

            // ── btnOk ────────────────────────────────────────────────────
            btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnOk.Location     = new System.Drawing.Point(370, 415);
            btnOk.Size         = new System.Drawing.Size(110, 35);
            btnOk.Text         = "Registrar ciclo";
            btnOk.Click       += btnOk_Click;

            // ── btnCancel ────────────────────────────────────────────────
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnCancel.Location     = new System.Drawing.Point(490, 415);
            btnCancel.Size         = new System.Drawing.Size(85, 35);
            btnCancel.Text         = "Cancelar";

            // ── Form ─────────────────────────────────────────────────────
            AcceptButton    = btnOk;
            CancelButton    = btnCancel;
            ClientSize      = new System.Drawing.Size(585, 465);
            Controls.AddRange(new System.Windows.Forms.Control[] { tabControl, btnOk, btnCancel });
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            Text            = "Ciclo de Análisis – Evapo-transpiración";

            tabControl.ResumeLayout(false);
            tabPaso1.ResumeLayout(false);
            tabPaso2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudEC_Inicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Inicial).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVolRef).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEC_Antes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Antes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLitros).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEC_Final).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudpH_Final).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl    tabControl;
        private System.Windows.Forms.TabPage       tabPaso1;
        private System.Windows.Forms.TabPage       tabPaso2;
        private System.Windows.Forms.Label         lblEC_Inicial;
        private System.Windows.Forms.NumericUpDown nudEC_Inicial;
        private System.Windows.Forms.Label         lblpH_Inicial;
        private System.Windows.Forms.NumericUpDown nudpH_Inicial;
        private System.Windows.Forms.Label         lblVolRef;
        private System.Windows.Forms.NumericUpDown nudVolRef;
        private System.Windows.Forms.Label         lblInfoPaso1;
        private System.Windows.Forms.Label         lblEC_Antes;
        private System.Windows.Forms.NumericUpDown nudEC_Antes;
        private System.Windows.Forms.Label         lblpH_Antes;
        private System.Windows.Forms.NumericUpDown nudpH_Antes;
        private System.Windows.Forms.Label         lblLitros;
        private System.Windows.Forms.NumericUpDown nudLitros;
        private System.Windows.Forms.Label         lblEC_Final;
        private System.Windows.Forms.NumericUpDown nudEC_Final;
        private System.Windows.Forms.Label         lblpH_Final;
        private System.Windows.Forms.NumericUpDown nudpH_Final;
        private System.Windows.Forms.Label         lblDeltaEC;
        private System.Windows.Forms.Label         lblDiagnostico;
        private System.Windows.Forms.Button        btnOk;
        private System.Windows.Forms.Button        btnCancel;
    }
}
