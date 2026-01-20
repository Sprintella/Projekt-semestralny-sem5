using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EwidencjaPojazdow
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            _vehiclesForReport = new List<Vehicle>();
        }

        private readonly List<Vehicle> _vehiclesForReport;

        public ReportForm(List<Vehicle> reportData)
        {
            InitializeComponent();
            _vehiclesForReport = reportData ?? new List<Vehicle>();
        }

        private void RaportForm_Load(object sender, EventArgs e)
        {
            ReportDataSource reportDataSource = new ReportDataSource("VehiclesDataSet", _vehiclesForReport);

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);

            reportViewer1.LocalReport.ReportEmbeddedResource = "EwidencjaPojazdow.Reports.EwidencjaPojazdow.rdlc";

            reportViewer1.RefreshReport();
        }

        public class Vehicle
        {
            public string Nr_rejestracyjny { get; set; }
            public string Marka { get; set; }
            public string Model { get; set; }
            public int Rok_produkcji { get; set; }
            public DateTime Data_przegladu { get; set; }
            public string Wlasciciel { get; set; }
        }

        private void btnExportToPdf_Click(object sender, EventArgs e)
        {
            try
            {
                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string extension;

                // Z jakiegoś powodu wersja .sln wywala błąd w tym miejscu, a wersja .exe nie ma tego problemu
                byte[] bytes = reportViewer1.LocalReport.Render("PDF", string.Empty, out mimeType, out encoding, out extension, out streamids, out warnings);

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.FileName = "ListaPojazdow_Przeglady.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.FileStream fs = new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                    }
                    MessageBox.Show("Raport został pomyślnie wyeksportowany do PDF.", "Eksport zakończony", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Wystąpił błąd podczas eksportu: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
