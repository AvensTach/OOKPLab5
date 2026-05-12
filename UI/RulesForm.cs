using System;
using System.Drawing;
using System.Windows.Forms;

namespace OOKPLab5.UI
{
    public partial class RulesForm : Form
    {
        public RulesForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "System Rules";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterParent;

            TextBox txtRules = new TextBox();
            txtRules.Multiline = true;
            txtRules.ReadOnly = true;
            txtRules.ScrollBars = ScrollBars.Vertical;
            txtRules.Dock = DockStyle.Fill;
            txtRules.Font = new Font("Arial", 10);

            txtRules.Text =
                "BUSINESS RULES FOR THE LOGIC PUZZLE:\r\n\r\n" +
                "1. Five philology students from England, France, Ukraine, Sweden, and Germany exchange classical poetry.\r\n\r\n" +
                "2. No student received the poetry book of their own country.\r\n\r\n" +
                "3. The Frenchman sent the German a volume of Swedish poetry.\r\n\r\n" +
                "4. The German poems were not sent by the student who received the Ukrainian poetry.\r\n\r\n" +
                "5. The student from the country whose poetry the Ukrainian received sent German poems to the student from the country whose poetry the Ukrainian sent.";

            this.Controls.Add(txtRules);
        }
    }
}