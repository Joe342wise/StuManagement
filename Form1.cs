using System.Windows.Forms;

namespace StuManagement
{
    public partial class Form1 : Form
    {
        // Database manager
        private readonly DatabaseManager dbManager = new();
        private List<Student> students = new();

        public Form1()
        {
            InitializeComponent();
            LoadGenderOptions();
            InitializeDatabase();
        }

        private void LoadGenderOptions()
        {
            comboBoxGender.Items.Add("Male");
            comboBoxGender.Items.Add("Female");
            comboBoxGender.Items.Add("Other");
        }

        private async void InitializeDatabase()
        {
            try
            {
                await dbManager.InitializeDatabaseAsync();
                await LoadStudentsFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}\n\nThe application will continue without database functionality.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadStudentsFromDatabase()
        {
            try
            {
                students = await dbManager.GetAllStudentsAsync();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load students: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = students;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || 
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtIndexNumber.Text) ||
                string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var student = new Student
                {
                    FirstName = txtFirstName.Text,
                    OtherName = txtOtherName.Text,
                    LastName = txtLastName.Text,
                    Department = txtDepartment.Text,
                    Gender = comboBoxGender.Text,
                    DoB = dateTimePickerDoB.Value,
                    IndexNumber = txtIndexNumber.Text
                };

                student.ID = await dbManager.AddStudentAsync(student);
                await LoadStudentsFromDatabase();
                ClearFields();
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add student: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || 
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtIndexNumber.Text) ||
                string.IsNullOrWhiteSpace(comboBoxGender.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                var student = new Student
                {
                    ID = id,
                    FirstName = txtFirstName.Text,
                    OtherName = txtOtherName.Text,
                    LastName = txtLastName.Text,
                    Department = txtDepartment.Text,
                    Gender = comboBoxGender.Text,
                    DoB = dateTimePickerDoB.Value,
                    IndexNumber = txtIndexNumber.Text
                };

                await dbManager.UpdateStudentAsync(student);
                await LoadStudentsFromDatabase();
                ClearFields();
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update student: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                await dbManager.DeleteStudentAsync(id);
                await LoadStudentsFromDatabase();
                ClearFields();
                MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete student: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtOtherName.Clear();
            txtLastName.Clear();
            txtDepartment.Clear();
            comboBoxGender.SelectedIndex = -1;
            txtIndexNumber.Clear();
            dateTimePickerDoB.Value = DateTime.Now;
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text;
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    await LoadStudentsFromDatabase();
                }
                else
                {
                    var searchResults = await dbManager.SearchStudentsAsync(searchText);
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = searchResults;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtFirstName.Text = dataGridView1.Rows[e.RowIndex].Cells["FirstName"].Value.ToString();
                txtOtherName.Text = dataGridView1.Rows[e.RowIndex].Cells["OtherName"].Value.ToString();
                txtLastName.Text = dataGridView1.Rows[e.RowIndex].Cells["LastName"].Value.ToString();
                txtDepartment.Text = dataGridView1.Rows[e.RowIndex].Cells["Department"].Value.ToString();
                comboBoxGender.Text = dataGridView1.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
                dateTimePickerDoB.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["DoB"].Value);
                txtIndexNumber.Text = dataGridView1.Rows[e.RowIndex].Cells["IndexNumber"].Value.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

