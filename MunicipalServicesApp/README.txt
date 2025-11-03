How to Compile:
- Open the solution in Visual Studio.
- Restore NuGet packages if prompted.
- Build the solution (Build > Build Solution).

How to Run:
- Set MainMenu as the startup form in Program.cs.
- Run the project (F5 or Debug > Start Debugging).

How to Use:
- On the Main Menu, click "Report Issues" to open the Report Issues form.
- Fill in the location, select a category, and provide a description.
- Optionally, attach a media file using the "Attach Media" button.
- Click "Submit" to report the issue (ensure all fields are filled to enable the button).
- Use "Back to Main Menu" to return to the main screen.

Troubleshooting Tips:
- **Build Errors**: If you encounter build errors, ensure the .NET Framework 4.8 workload is installed in Visual Studio (modify via Visual Studio Installer).
- **Form Not Displaying**: Check that all controls are properly initialized in the InitializeComponent method and that no syntax errors exist.
- **File Dialog Not Working**: Run Visual Studio as Administrator to ensure file access permissions are granted.
- **Responsiveness Issues**: If the layout appears distorted on different screen sizes, adjust the TableLayoutPanel row and column percentages or add more rows as needed.
- **Validation Not Updating**: Ensure event handlers (TextChanged, SelectedIndexChanged) are correctly wired to the ValidateFields method.