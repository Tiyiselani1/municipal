using System;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent(); // Initialize the form's UI components via the designer
        }

        private void InitializeComponent()
        {
            // Initialize button controls for the main menu
            this.btnReportIssues = new Button();         // Button to navigate to Report Issues form
            this.btnLocalEvents = new Button();          // Button to navigate to Local Events and Announcements form
            this.btnServiceRequests = new Button();      // Button to navigate to Service Request Status form (disabled for Task 3)

            // Configure Report Issues button
            this.btnReportIssues.Location = new System.Drawing.Point(100, 50); // Position at x=100, y=50
            this.btnReportIssues.Size = new System.Drawing.Size(200, 40);     // Set width=200, height=40
            this.btnReportIssues.Text = "Report Issues";                       // Set button text
            this.btnReportIssues.Click += new EventHandler(btnReportIssues_Click); // Attach click event handler

            // Configure Local Events and Announcements button
            this.btnLocalEvents.Location = new System.Drawing.Point(100, 100); // Position at x=100, y=100
            this.btnLocalEvents.Size = new System.Drawing.Size(200, 40);      // Set width=200, height=40
            this.btnLocalEvents.Text = "Local Events and Announcements";      // Set button text
            this.btnLocalEvents.Enabled = true;                               // Enable the button for interaction
            this.btnLocalEvents.Click += new EventHandler(btnLocalEvents_Click); // Attach click event handler

            // Configure Service Request Status button (disabled for Task 3)
            this.btnServiceRequests.Location = new System.Drawing.Point(100, 150); // Position at x=100, y=150
            this.btnServiceRequests.Size = new System.Drawing.Size(200, 40);     // Set width=200, height=40
            this.btnServiceRequests.Text = "Service Request Status";             // Set button text
            this.btnServiceRequests.Enabled = false;                            // Disable button as this is for Task 3
            this.btnServiceRequests.Click += new EventHandler(btnServiceRequests_Click); // Attach click event handler (inactive)

            // Configure the main form properties
            this.ClientSize = new System.Drawing.Size(400, 300); // Set form size to width=400, height=300
            this.Controls.Add(this.btnReportIssues);             // Add Report Issues button to the form
            this.Controls.Add(this.btnLocalEvents);              // Add Local Events and Announcements button to the form
            this.Controls.Add(this.btnServiceRequests);          // Add Service Request Status button to the form
            this.Text = "Municipal Services";                    // Set the form title
            this.BackColor = System.Drawing.Color.LightGray;     // Set background color to light gray
        }

        private Button btnReportIssues;     // Field for Report Issues button
        private Button btnLocalEvents;      // Field for Local Events and Announcements button
        private Button btnServiceRequests;  // Field for Service Request Status button

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            // Create and show a new ReportIssues form, then hide the current MainMenu
            ReportIssues reportIssues = new ReportIssues();
            reportIssues.Show();
            this.Hide();
        }

        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            // Create and show a new LocalEventsAndAnnouncements form, bring it to the front, and hide the current MainMenu
            LocalEventsAndAnnouncements localEvents = new LocalEventsAndAnnouncements();
            localEvents.Show();
            localEvents.BringToFront(); // Ensure the new form is the topmost window
            this.Hide();
        }

        private void btnServiceRequests_Click(object sender, EventArgs e)
        {
            // Create and show a new ServiceRequestStatus form, bring it to the front, and hide the current MainMenu
            // Note: This method is inactive as the button is disabled for Task 3
            ServiceRequestStatus serviceRequestStatus = new ServiceRequestStatus();
            serviceRequestStatus.Show();
            serviceRequestStatus.BringToFront(); // Ensure the new form is the topmost window
            this.Hide();
        }
    }
}