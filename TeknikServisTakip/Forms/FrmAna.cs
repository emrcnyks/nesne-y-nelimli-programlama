using System;
using System.Windows.Forms;

namespace TeknikServisTakip.Forms
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            Ac(new FrmMusteri());
        }

        private void btnPersoneller_Click(object sender, EventArgs e)
        {
            Ac(new FrmPersonel());
        }

        private void btnYeniIsEmri_Click(object sender, EventArgs e)
        {
            Ac(new FrmIsEmri());
        }

        private void btnTakip_Click(object sender, EventArgs e)
        {
            Ac(new FrmTakip());
        }

        private void Ac(Form form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
        }
    }
}
