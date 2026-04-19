using System;
using System.Windows.Forms;

namespace Seguimiento_Fragaria
{
    /// <summary>
    /// Diálogo guiado en dos pasos para registrar un ciclo de análisis ET.
    /// </summary>
    public partial class FormCicloAnalisis : Form
    {
        public CicloAnalisis Ciclo { get; private set; } = new();

        public FormCicloAnalisis()
        {
            InitializeComponent();

            // Calcular preview en tiempo real al cambiar cualquier valor
            foreach (var nud in new NumericUpDown[]
            {
                nudEC_Inicial, nudpH_Inicial, nudVolRef,
                nudEC_Antes,   nudpH_Antes,   nudLitros,
                nudEC_Final,   nudpH_Final
            })
                nud.ValueChanged += (_, _) => ActualizarPreview();

            ActualizarPreview();
        }

        // ── Preview en tiempo real ────────────────────────────────────────

        private void ActualizarPreview()
        {
            double ecIni   = (double)nudEC_Inicial.Value;
            double ecFinal = (double)nudEC_Final.Value;
            double volRef  = (double)nudVolRef.Value;
            double litros  = (double)nudLitros.Value;

            if (ecIni <= 0 || ecFinal <= 0 || litros <= 0)
            {
                lblDeltaEC.Text     = "Completa todos los campos para ver el resultado.";
                lblDiagnostico.Text = "";
                return;
            }

            double ecEsperada = AnalisisEvapotranspiracion.CalcularEC_EsperadaSinNutrientes(ecIni, volRef, litros);
            double deltaEC    = AnalisisEvapotranspiracion.CalcularDeltaEC_Corregida(ecIni, ecFinal, volRef, litros);

            lblDeltaEC.ForeColor = deltaEC < 0
                ? System.Drawing.Color.DarkGreen
                : System.Drawing.Color.DarkRed;

            lblDeltaEC.Text =
                $"EC esperada (solo agua): {ecEsperada:0.000}   ΔEC corregido: {deltaEC:+0.000;-0.000}";

            var cicloPreview = new CicloAnalisis
            {
                EC_Inicial         = ecIni,
                pH_Inicial         = (double)nudpH_Inicial.Value,
                VolumenRef_L       = volRef,
                LitrosRepuestos    = litros,
                EC_AntesReposicion = (double)nudEC_Antes.Value,
                pH_AntesReposicion = (double)nudpH_Antes.Value,
                EC_Final           = ecFinal,
                pH_Final           = (double)nudpH_Final.Value,
                FechaInicio        = DateTime.Now,
                FechaReposicion    = DateTime.Now,
                FechaFinal         = DateTime.Now
            };
            lblDiagnostico.Text = cicloPreview.Diagnostico;
        }

        // ── Aceptar ───────────────────────────────────────────────────────

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Forzar que los NumericUpDown confirmen el valor tecleado
            // antes de leerlos. Sin esto, si el usuario no pulsó Tab,
            // el control aún muestra el texto pero Value sigue en 0.
            ValidateChildren();

            if ((double)nudEC_Inicial.Value <= 0 || (double)nudLitros.Value <= 0)
            {
                MessageBox.Show(
                    "Introduce al menos EC inicial y litros repuestos.",
                    "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            Ciclo = new CicloAnalisis
            {
                FechaInicio        = DateTime.Now,
                EC_Inicial         = (double)nudEC_Inicial.Value,
                pH_Inicial         = (double)nudpH_Inicial.Value,
                VolumenRef_L       = (double)nudVolRef.Value,
                FechaReposicion    = DateTime.Now,
                EC_AntesReposicion = (double)nudEC_Antes.Value,
                pH_AntesReposicion = (double)nudpH_Antes.Value,
                LitrosRepuestos    = (double)nudLitros.Value,
                FechaFinal         = DateTime.Now,
                EC_Final           = (double)nudEC_Final.Value,
                pH_Final           = (double)nudpH_Final.Value,
            };
        }
    }
}
