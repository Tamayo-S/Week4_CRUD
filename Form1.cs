
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Text;
using System.Linq;

namespace Week4_CRUD
{
    public partial class Form1 : Form
    {
        private readonly StudentRepository repository =
            new StudentRepository();
        private string signedInUser = "";

        public Form1()
        {
            InitializeComponent();

            this.Shown += (sender, e) => LoadSavedCourse();
        }
        public Form1(string username) : this()
        {
            signedInUser = username;

            this.Text = "Student Management System (Updated) - "
                + username + " | Version "
                + Application.ProductVersion;
        }

        // Load database records
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                repository.TestConnection();
                LoadStudents();

                lblStatus.Text = "Status: Database connected.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // Display student records
        private void LoadStudents()
        {
            dgvStudents.DataSource = repository.GetAll();
            dgvStudents.ClearSelection();
        }

        // Validate input fields
        private bool ValidateInputs(out int yearLevel)
        {
            yearLevel = 0;

            string fullName = txtFullName.Text.Trim();
            string course = txtCourse.Text.Trim();

            if (!fullName.Any(char.IsLetter) ||
    fullName.Any(char.IsDigit))
            {
                MessageBox.Show(
                    "Please enter a valid student name without numbers.",
                    "Invalid Name",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtFullName.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(txtYearLevel.Text))
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Required Fields",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (fullName.Length > 100 || course.Length > 20)
            {
                MessageBox.Show(
                    "Name must not exceed 100 characters and course must not exceed 20 characters.",
                    "Invalid Length",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!int.TryParse(txtYearLevel.Text.Trim(), out yearLevel))
            {
                MessageBox.Show(
                    "Please enter a numeric year level.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtYearLevel.Focus();
                return false;
            }

            if (yearLevel < 1 || yearLevel > 4)
            {
                MessageBox.Show(
                    "Year level must be between 1 and 4.",
                    "Invalid Year Level",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtYearLevel.Focus();
                return false;
            }

            return true;
        }

        // Add student
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int yearLevel))
            {
                lblStatus.Text = "Status: Invalid input.";
                return;
            }

            try
            {
                bool added = repository.Add(
                    txtFullName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    yearLevel);

                if (added)
                {
                    lblStatus.Text =
                        "Status: Student successfully added.";

                    ClearInputs();

                    MessageBox.Show(
                        "Student successfully added.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadStudents();
                }
                else
                {
                    lblStatus.Text = "Status: Student was not added.";

                    MessageBox.Show(
                        "Unable to add the student.",
                        "Add Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // Clear input fields
        private void ClearInputs()
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtCourse.Clear();
            txtYearLevel.Clear();

            dgvStudents.ClearSelection();
            txtFullName.Focus();
        }

        // Friendly database error message
        private void ShowDatabaseError()
        {
            MessageBox.Show(
                "A database error occurred. Please check your connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            lblStatus.Text = "Status: Database operation failed.";
        }

        private void lblCourse_Click(object sender, EventArgs e)
        {
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore column header clicks
            if (e.RowIndex < 0)
            {
                return;
            }

            // Get the selected student
            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

            // Display student information
            txtStudentId.Text = Convert.ToString(row.Cells["StudentId"].Value);
            txtFullName.Text = Convert.ToString(row.Cells["FullName"].Value);
            txtCourse.Text = Convert.ToString(row.Cells["Course"].Value);
            txtYearLevel.Text = Convert.ToString(row.Cells["YearLevel"].Value);

            // Display status
            lblStatus.Text = "Status: Student selected.";
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if a student is selected
            if (dgvStudents.SelectedRows.Count != 1 ||
                !int.TryParse(txtStudentId.Text, out int studentId) ||
                Convert.ToString(dgvStudents.SelectedRows[0]
                    .Cells["StudentId"].Value) != txtStudentId.Text)
            {
                MessageBox.Show(
                    "Please select a student to update.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            // Validate input fields
            if (!ValidateInputs(out int yearLevel))
            {
                lblStatus.Text = "Status: Invalid input.";
                return;
            }

            try
            {
                bool updated = repository.Update(
                    studentId,
                    txtFullName.Text.Trim(),
                    txtCourse.Text.Trim(),
                    yearLevel);

                if (updated)
                {
                    LoadStudents();
                    ClearInputs();

                    lblStatus.Text =
                        "Status: Student successfully updated.";

                    MessageBox.Show(
                        "Student successfully updated.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "Status: Student was not updated.";

                    MessageBox.Show(
                        "Unable to update the selected student.",
                        "Update Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check if a student is selected
            if (dgvStudents.SelectedRows.Count != 1 ||
                !int.TryParse(txtStudentId.Text, out int studentId) ||
                Convert.ToString(dgvStudents.SelectedRows[0]
                    .Cells["StudentId"].Value) != txtStudentId.Text)
            {
                MessageBox.Show(
                    "Please select a student to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                lblStatus.Text = "Status: No student selected.";
                return;
            }

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete Student ID " +
                studentId + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            // Cancel deletion
            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion canceled.";
                return;
            }

            try
            {
                bool deleted = repository.Delete(studentId);

                if (deleted)
                {
                    LoadStudents();
                    ClearInputs();

                    lblStatus.Text =
                        "Status: Student successfully deleted.";

                    MessageBox.Show(
                        "Student successfully deleted.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "Status: Student was not deleted.";

                    MessageBox.Show(
                        "Unable to delete the selected student.",
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();

            lblStatus.Text = "Status: Input fields cleared.";
        }

        private void btnSaveSetting_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCourse.Text))
                {
                    MessageBox.Show("Please enter a course first.");
                    return;
                }

                SettingsHelper.SaveCourse(txtCourse.Text.Trim());

                MessageBox.Show("Course setting saved successfully!");
            }
            catch (UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR",
     "Failed to save course setting for user: "
     + signedInUser + " - Access denied.");

                MessageBox.Show(
                    "Permission denied. Unable to save setting.");
            }
            catch (System.IO.IOException)
            {
                AppLogger.Log("ERROR",
    "Failed to save course setting for user: "
    + signedInUser + " - File error.");

                MessageBox.Show(
                    "Unable to save the setting file.");
            }
        }

        private void LoadSavedCourse()
        {
            try
            {
                txtCourse.Text = SettingsHelper.LoadCourse();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unable to access saved settings.");
            }
            catch (System.IO.IOException)
            {
                MessageBox.Show("Unable to read saved settings.");
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "CSV Files (*.csv)|*.csv";
            dialog.FileName = "Student_Report.csv";
            dialog.DefaultExt = "csv";
            dialog.AddExtension = true;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (StreamWriter writer = new StreamWriter(
                    dialog.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("StudentId,FullName,Course,YearLevel");

                    foreach (DataGridViewRow row in dgvStudents.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string id = CsvField(row.Cells["StudentId"].Value);
                        string name = CsvField(row.Cells["FullName"].Value);
                        string course = CsvField(row.Cells["Course"].Value);
                        string year = CsvField(row.Cells["YearLevel"].Value);

                        writer.WriteLine($"{id},{name},{course},{year}");
                    }
                }

                MessageBox.Show("Student report exported successfully!");
                lblStatus.Text = "Status: Report exported.";
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Permission denied. Unable to export report.");
            }
            catch (IOException)
            {
                MessageBox.Show("Unable to save the report file.");
            }
        }

        private string CsvField(object? value)
        {
            string text = Convert.ToString(value) ?? "";

            if (text.Length > 0 &&
                "=+-@\t\r\n".Contains(text[0]))
            {
                text = "'" + text;
            }

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}