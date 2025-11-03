using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class ReportIssues : Form
    {
        public static List<Issue> IssuesList = new List<Issue>();

        public ReportIssues()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel = new TableLayoutPanel();
            this.txtLocation = new TextBox();
            this.cmbCategory = new ComboBox();
            this.rtbDescription = new RichTextBox();
            this.btnAttachMedia = new Button();
            this.btnSubmit = new Button();
            this.lblEngagement = new Label();
            this.btnBack = new Button();
            this.progressBar1 = new ProgressBar();
            this.lblLocation = new Label();
            this.lblCategory = new Label();
            this.lblDescription = new Label();

            // TableLayoutPanel
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.RowCount = 6;
            this.tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            this.tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tableLayoutPanel.Dock = DockStyle.Fill;

            // lblLocation
            this.lblLocation.Text = "Location:";
            this.tableLayoutPanel.Controls.Add(this.lblLocation, 0, 0);

            // txtLocation
            this.txtLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtLocation.TextChanged += new EventHandler(txtLocation_TextChanged);
            this.tableLayoutPanel.Controls.Add(this.txtLocation, 1, 0);

            // lblCategory
            this.lblCategory.Text = "Category:";
            this.tableLayoutPanel.Controls.Add(this.lblCategory, 0, 1);

            // cmbCategory
            this.cmbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.SelectedIndexChanged += new EventHandler(cmbCategory_SelectedIndexChanged);
            this.tableLayoutPanel.Controls.Add(this.cmbCategory, 1, 1);

            // lblDescription
            this.lblDescription.Text = "Description:";
            this.tableLayoutPanel.Controls.Add(this.lblDescription, 0, 2);

            // rtbDescription
            this.rtbDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.rtbDescription.TextChanged += new EventHandler(rtbDescription_TextChanged);
            this.tableLayoutPanel.Controls.Add(this.rtbDescription, 1, 2);

            // btnAttachMedia
            this.btnAttachMedia.Text = "Attach Media";
            this.btnAttachMedia.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnAttachMedia.Click += new EventHandler(btnAttachMedia_Click);
            this.tableLayoutPanel.Controls.Add(this.btnAttachMedia, 1, 3);

            // btnSubmit
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSubmit.Click += new EventHandler(btnSubmit_Click);
            this.tableLayoutPanel.Controls.Add(this.btnSubmit, 1, 4);

            // btnBack
            this.btnBack.Text = "Back to Main Menu";
            this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnBack.Click += new EventHandler(btnBack_Click);
            this.tableLayoutPanel.Controls.Add(this.btnBack, 0, 4);

            // lblEngagement
            this.lblEngagement.Text = "Thank you for reporting!";
            this.lblEngagement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tableLayoutPanel.Controls.Add(this.lblEngagement, 1, 5);

            // progressBar1
            this.progressBar1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.progressBar1.Maximum = 100;
            this.progressBar1.Value = 0;
            this.tableLayoutPanel.Controls.Add(this.progressBar1, 1, 5);

            // Form
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.tableLayoutPanel);
            this.Text = "Report Issues";
            this.BackColor = System.Drawing.Color.LightGray;
            this.Load += new EventHandler(ReportIssues_Load);
        }

        private TableLayoutPanel tableLayoutPanel;
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private Button btnAttachMedia;
        private Button btnSubmit;
        private Label lblEngagement;
        private Button btnBack;
        private ProgressBar progressBar1;
        private Label lblLocation;
        private Label lblCategory;
        private Label lblDescription;

        private void ReportIssues_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.AddRange(new string[] { "Sanitation", "Roads", "Utilities" });
        }

        private void btnAttachMedia_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif|Document Files|*.doc;*.docx;*.pdf",
                Title = "Select a File"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                MessageBox.Show($"Attached: {filePath}", "File Attached", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string location = txtLocation.Text;
            string category = cmbCategory.SelectedItem?.ToString();
            string description = rtbDescription.Text;

            if (string.IsNullOrWhiteSpace(location) || category == null || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            IssuesList.Add(new Issue
            {
                Location = location,
                Category = category,
                Description = description
            });

            MessageBox.Show("Issue reported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblEngagement.Text = "Thank you for reporting!";
            progressBar1.Value = 100;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Hide();
        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {
            ValidateFields();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateFields();
        }

        private void rtbDescription_TextChanged(object sender, EventArgs e)
        {
            ValidateFields();
        }

        private void ValidateFields()
        {
            bool isValid = !string.IsNullOrWhiteSpace(txtLocation.Text) &&
                          cmbCategory.SelectedIndex != -1 &&
                          !string.IsNullOrWhiteSpace(rtbDescription.Text);
            btnSubmit.Enabled = isValid;
            lblEngagement.Text = isValid ? "All fields are valid!" : "Please fill in all fields.";
            progressBar1.Value = isValid ? 50 : 0; // Partial progress for valid input
        }
    }

    public class Issue
    {
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
    }
}