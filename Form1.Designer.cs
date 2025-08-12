namespace StuManagement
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            txtFirstName = new TextBox();
            label1 = new Label();
            txtOtherName = new TextBox();
            txtDepartment = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtIndexNumber = new TextBox();
            label7 = new Label();
            txtLastName = new TextBox();
            comboBoxGender = new ComboBox();
            dateTimePickerDoB = new DateTimePicker();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            firstName = new DataGridViewTextBoxColumn();
            otherName = new DataGridViewTextBoxColumn();
            lastName = new DataGridViewTextBoxColumn();
            department = new DataGridViewTextBoxColumn();
            gender = new DataGridViewTextBoxColumn();
            indexNumber = new DataGridViewTextBoxColumn();
            dob = new DataGridViewTextBoxColumn();
            label8 = new Label();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 7;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(label2, 2, 0);
            tableLayoutPanel1.Controls.Add(txtFirstName, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtOtherName, 1, 1);
            tableLayoutPanel1.Controls.Add(txtDepartment, 3, 0);
            tableLayoutPanel1.Controls.Add(label3, 0, 1);
            tableLayoutPanel1.Controls.Add(label4, 2, 1);
            tableLayoutPanel1.Controls.Add(label5, 4, 1);
            tableLayoutPanel1.Controls.Add(label6, 0, 2);
            tableLayoutPanel1.Controls.Add(txtIndexNumber, 3, 2);
            tableLayoutPanel1.Controls.Add(label7, 2, 2);
            tableLayoutPanel1.Controls.Add(txtLastName, 1, 2);
            tableLayoutPanel1.Controls.Add(comboBoxGender, 3, 1);
            tableLayoutPanel1.Controls.Add(dateTimePickerDoB, 5, 1);
            tableLayoutPanel1.Controls.Add(dataGridView1, 3, 5);
            tableLayoutPanel1.Controls.Add(label8, 0, 5);
            tableLayoutPanel1.Controls.Add(txtSearch, 1, 5);
            tableLayoutPanel1.Controls.Add(btnAdd, 1, 4);
            tableLayoutPanel1.Controls.Add(btnUpdate, 2, 4);
            tableLayoutPanel1.Controls.Add(btnDelete, 3, 4);
            tableLayoutPanel1.Controls.Add(btnClear, 5, 4);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 13F));
            tableLayoutPanel1.Size = new Size(933, 400);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(230, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 33);
            label2.TabIndex = 4;
            label2.Text = "Department";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFirstName
            // 
            txtFirstName.Dock = DockStyle.Fill;
            txtFirstName.Location = new Point(99, 3);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(125, 27);
            txtFirstName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 33);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtOtherName
            // 
            txtOtherName.Dock = DockStyle.Fill;
            txtOtherName.Location = new Point(99, 36);
            txtOtherName.Name = "txtOtherName";
            txtOtherName.Size = new Size(125, 27);
            txtOtherName.TabIndex = 1;
            // 
            // txtDepartment
            // 
            tableLayoutPanel1.SetColumnSpan(txtDepartment, 3);
            txtDepartment.Dock = DockStyle.Fill;
            txtDepartment.Location = new Point(339, 3);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(451, 27);
            txtDepartment.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(3, 33);
            label3.Name = "label3";
            label3.Size = new Size(90, 34);
            label3.TabIndex = 5;
            label3.Text = "Other Name";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(230, 33);
            label4.Name = "label4";
            label4.Size = new Size(103, 34);
            label4.TabIndex = 6;
            label4.Text = "Gender";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Location = new Point(496, 33);
            label5.Name = "label5";
            label5.Size = new Size(38, 34);
            label5.TabIndex = 8;
            label5.Text = "DoB";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(3, 67);
            label6.Name = "label6";
            label6.Size = new Size(90, 33);
            label6.TabIndex = 9;
            label6.Text = "Last Name";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtIndexNumber
            // 
            tableLayoutPanel1.SetColumnSpan(txtIndexNumber, 3);
            txtIndexNumber.Dock = DockStyle.Fill;
            txtIndexNumber.Location = new Point(339, 70);
            txtIndexNumber.Name = "txtIndexNumber";
            txtIndexNumber.Size = new Size(451, 27);
            txtIndexNumber.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Location = new Point(230, 67);
            label7.Name = "label7";
            label7.Size = new Size(103, 33);
            label7.TabIndex = 10;
            label7.Text = "Index Number";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLastName
            // 
            txtLastName.Dock = DockStyle.Fill;
            txtLastName.Location = new Point(99, 70);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(125, 27);
            txtLastName.TabIndex = 12;
            // 
            // comboBoxGender
            // 
            comboBoxGender.Dock = DockStyle.Fill;
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Location = new Point(339, 36);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(151, 28);
            comboBoxGender.TabIndex = 13;
            // 
            // dateTimePickerDoB
            // 
            dateTimePickerDoB.Dock = DockStyle.Fill;
            dateTimePickerDoB.Location = new Point(540, 36);
            dateTimePickerDoB.Name = "dateTimePickerDoB";
            dateTimePickerDoB.Size = new Size(250, 27);
            dateTimePickerDoB.TabIndex = 14;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, firstName, otherName, lastName, department, gender, indexNumber, dob });
            tableLayoutPanel1.SetColumnSpan(dataGridView1, 7);
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 171);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(930, 226);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.Width = 125;
            // 
            // firstName
            // 
            firstName.DataPropertyName = "FirstName";
            firstName.HeaderText = "First Name";
            firstName.MinimumWidth = 6;
            firstName.Name = "firstName";
            firstName.Width = 125;
            // 
            // otherName
            // 
            otherName.DataPropertyName = "OtherName";
            otherName.HeaderText = "Other Name";
            otherName.MinimumWidth = 6;
            otherName.Name = "otherName";
            otherName.Width = 125;
            // 
            // lastName
            // 
            lastName.DataPropertyName = "LastName";
            lastName.HeaderText = "Last Name";
            lastName.MinimumWidth = 6;
            lastName.Name = "lastName";
            lastName.Width = 125;
            // 
            // department
            // 
            department.DataPropertyName = "Department";
            department.HeaderText = "Department";
            department.MinimumWidth = 6;
            department.Name = "department";
            department.Width = 125;
            // 
            // gender
            // 
            gender.DataPropertyName = "Gender";
            gender.HeaderText = "Gender";
            gender.MinimumWidth = 6;
            gender.Name = "gender";
            gender.Resizable = DataGridViewTriState.True;
            gender.SortMode = DataGridViewColumnSortMode.NotSortable;
            gender.Width = 125;
            // 
            // indexNumber
            // 
            indexNumber.DataPropertyName = "IndexNumber";
            indexNumber.HeaderText = "Index Number";
            indexNumber.MinimumWidth = 6;
            indexNumber.Name = "indexNumber";
            indexNumber.Width = 125;
            // 
            // dob
            // 
            dob.DataPropertyName = "DoB";
            dob.HeaderText = "DoB";
            dob.MinimumWidth = 6;
            dob.Name = "dob";
            dob.Width = 125;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(3, 135);
            label8.Name = "label8";
            label8.Size = new Size(90, 33);
            label8.TabIndex = 16;
            label8.Text = "Search:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            tableLayoutPanel1.SetColumnSpan(txtSearch, 4);
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(99, 138);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(435, 27);
            txtSearch.TabIndex = 17;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Location = new Point(99, 103);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 29);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Location = new Point(230, 103);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(103, 29);
            btnUpdate.TabIndex = 19;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Location = new Point(339, 103);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(151, 29);
            btnDelete.TabIndex = 20;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.Location = new Point(540, 103);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(250, 29);
            btnClear.TabIndex = 21;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 400);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private TextBox txtOtherName;
        private TextBox txtFirstName;
        private Label label2;
        private TextBox txtDepartment;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtIndexNumber;
        private Label label7;
        private TextBox txtLastName;
        private ComboBox comboBoxGender;
        private DateTimePicker dateTimePickerDoB;
        private DataGridView dataGridView1;
        private Label label8;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn firstName;
        private DataGridViewTextBoxColumn otherName;
        private DataGridViewTextBoxColumn lastName;
        private DataGridViewTextBoxColumn department;
        private DataGridViewTextBoxColumn gender;
        private DataGridViewTextBoxColumn indexNumber;
        private DataGridViewTextBoxColumn dob;
    }
}
