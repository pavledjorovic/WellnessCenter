using Client.FormsEmployee;
using Common;
using Common.Communication;
using Domain;

namespace Client.GuiController
{
    internal class CertificateGuiController
    {
        private UCCertificate addCertificate;

        internal Control CreateCertificate()
        {
            addCertificate = new UCCertificate();
            addCertificate.BtnAdd.Click += AddCertificate;
            return addCertificate;
        }

        private void AddCertificate(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(addCertificate.TxtName.Text) ||
                    addCertificate.cmbCertificateType.SelectedItem == null)
                {
                    MessageBox.Show("Sva polja moraju biti popunjena!");
                    return;
                }
                Certificate certificate = new Certificate
                {
                    Name = addCertificate.TxtName.Text,
                    CertificateType = Enum.Parse<CertificateType>(addCertificate.cmbCertificateType.SelectedItem.ToString())
                };

                Response response = Communication.Instance.CreateCertificate(certificate);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Sertifikat uspešno dodat!");
                    addCertificate.Visible = false;
                }
                else
                {
                    MessageBox.Show("Greška prilikom dodavanja sertifikata: " + response.ExceptionMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dogodila se greška: " + ex.Message);
            }
        }
    }
}