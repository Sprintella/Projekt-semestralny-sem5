using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static EwidencjaPojazdow.ReportForm;

namespace EwidencjaPojazdow
{
    public partial class VehicleLog : Form
    {
        public VehicleLog()
        {
            InitializeComponent();
            DataGridViewDarkStyle(dgvVehicles);
            UpdateRemoveButtonState();
        }

        private void DataGridViewDarkStyle(DataGridView dgv)
        {
            // Kolory bazowe
            Color backColor = Color.FromArgb(38, 40, 42);         // tło
            Color altRowColor = Color.FromArgb(32, 34, 35);       // naprzemienne wiersze
            Color gridColor = Color.FromArgb(60, 60, 60);         // linie siatki
            Color headerBack = Color.FromArgb(33, 35, 36);        // nagłówek
            Color headerText = Color.WhiteSmoke;
            Color textColor = Color.Gainsboro;
            Color selectionBack = Color.FromArgb(86, 86, 86);
            Color selectionText = Color.White;

            // Tło i ramki
            dgv.BackgroundColor = backColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = gridColor;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;

            // Styl nagłówków
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = headerText;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBack;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = headerText;

            // Styl wierszy
            dgv.DefaultCellStyle.BackColor = backColor;
            dgv.DefaultCellStyle.ForeColor = textColor;
            dgv.DefaultCellStyle.SelectionBackColor = selectionBack;
            dgv.DefaultCellStyle.SelectionForeColor = selectionText;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            // Naprzemienne wiersze
            dgv.AlternatingRowsDefaultCellStyle.BackColor = altRowColor;

            // Styl całej tabeli
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 28;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            // Zaokrąglony efekt / padding
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersHeight = 32;

            // Scrollbary ciemniejsze
            dgv.ScrollBars = ScrollBars.Both;

            // Brak domyślnego podświetlenia aktywnej komórki
            dgv.CurrentCell = null;
        }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            bool allFilled = true;
            foreach (TextBox tb in Controls.OfType<TextBox>())
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    allFilled = false;
                    break;
                }
            }
            btnAdd.Enabled = allFilled;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (IsValidRegistrationNo() & IsValidProductionYear() & IsValidInspectionDate())
            {
                dgvVehicles.Rows.Add(txtBoxRegistrationNo.Text, txtBoxBrand.Text, txtBoxModel.Text, txtBoxProductionYear.Text, txtBoxInspectionDate.Text, txtBoxOwner.Text);
                btnGenerateReport.Enabled = true;
                btnGenerateReport.BackColor = Color.FromArgb(12, 106, 150);
            }
        }

        private void btnAdd_EnabledChanged(object sender, EventArgs e)
        {
            if (btnAdd.Enabled) btnAdd.BackColor = Color.FromArgb(39, 130, 31);
            else btnAdd.BackColor = Color.FromArgb(45, 56, 44);
        }

        private void txtBoxBlockSpace_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;
        }

        private void txtBoxYearOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
                return;
            }

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        Color invalidDataColor = Color.FromArgb(61, 34, 36);
        Color validDataColor = Color.FromArgb(40, 43, 45);

        private bool IsValidRegistrationNo()
        {
            string pattern = @"^[A-Za-z0-9]+$";
            if (System.Text.RegularExpressions.Regex.IsMatch(txtBoxRegistrationNo.Text, pattern))
            {
                txtBoxRegistrationNo.BackColor = validDataColor;
                return true;
            }
            txtBoxRegistrationNo.BackColor = invalidDataColor;
            return false;
        }

        private bool IsValidProductionYear()
        {
            if (int.TryParse(txtBoxProductionYear.Text, out int year))
            {
                if (year >= 1900 && year <= DateTime.Now.Year)
                {
                    txtBoxProductionYear.BackColor = validDataColor;
                    return true;
                }
            }
            txtBoxProductionYear.BackColor = invalidDataColor;
            return false;
        }

        private bool IsValidInspectionDate()
        {
            if (DateTime.TryParse(txtBoxInspectionDate.Text, out DateTime inspectionDate))
            {
                txtBoxInspectionDate.BackColor = validDataColor;
                return true;
            }
            txtBoxInspectionDate.BackColor = invalidDataColor;
            return false;
        }

        private void UpdateRemoveButtonState()
        {
            if (dgvVehicles.SelectedRows.Count > 0)
            {
                btnRemove.Enabled = true;
            }
            else
            {
                btnRemove.Enabled = false;
            }
        }

        private void dgvVehicles_SelectionChanged(object sender, EventArgs e)
        {
            UpdateRemoveButtonState();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.SelectedRows.Count > 0)
            {
                List<DataGridViewRow> rowsToDelete = new List<DataGridViewRow>();

                foreach (DataGridViewRow row in dgvVehicles.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        rowsToDelete.Add(row);
                    }
                }

                foreach (DataGridViewRow row in rowsToDelete)
                {
                    dgvVehicles.Rows.Remove(row);

                    if (dgvVehicles.Rows.Count == 1)                     {
                        btnGenerateReport.Enabled = false;
                        btnGenerateReport.BackColor = Color.FromArgb(102, 142, 160);
                    }
                }
            }
            else
            {
                return;
            }
        }

        private void btnRemove_EnabledChanged(object sender, EventArgs e)
        {
            if (btnRemove.Enabled) btnRemove.BackColor = Color.FromArgb(193, 36, 36);
            else btnRemove.BackColor = Color.FromArgb(181, 99, 100);
        }

        private List<Vehicle> GetVehiclesFromDataGridView()
        {
            DataGridView dgv = this.dgvVehicles;

            List<Vehicle> vehicleList = new List<Vehicle>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                try
                {
                    Vehicle vehicle = new Vehicle
                    {
                        Nr_rejestracyjny = row.Cells[0].Value?.ToString() ?? string.Empty,
                        Marka = row.Cells[1].Value?.ToString() ?? string.Empty,
                        Model = row.Cells[2].Value?.ToString() ?? string.Empty,

                        Rok_produkcji = int.Parse(row.Cells[3].Value?.ToString() ?? "0"),

                        Data_przegladu = DateTime.Parse(row.Cells[4].Value?.ToString() ?? DateTime.MinValue.ToString()),

                        Wlasciciel = row.Cells[5].Value?.ToString() ?? string.Empty
                    };

                    vehicleList.Add(vehicle);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd konwersji danych w wierszu: {ex.Message}", "Błąd danych", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return vehicleList;
        }

        private List<Vehicle> GetVehiclesForCurrentMonthReview()
        {
            List<Vehicle> allVehicles = GetVehiclesFromDataGridView();

            DateTime today = DateTime.Today;
            int currentMonth = today.Month;
            int currentYear = today.Year;

            var filteredVehicles = allVehicles
                .Where(v => v.Data_przegladu.Month == currentMonth &&
                            v.Data_przegladu.Year == currentYear)
                .ToList();

            return filteredVehicles;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            List<Vehicle> vehiclesToReport = GetVehiclesForCurrentMonthReview();

            ReportForm reportWindow = new ReportForm(vehiclesToReport);

            reportWindow.ShowDialog();
        }
    }
}
