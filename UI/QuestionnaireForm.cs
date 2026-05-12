using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OOKPLab5.UI
{
    public partial class QuestionnaireForm : Form
    {
        public string ResultData { get; private set; }

        private RadioButton rbFullSolution, rbUkraine, rbEngland, rbFrance, rbGermany, rbSweden;
        private CheckBox chkUseDefaults;
        private NumericUpDown nudRuleCount;
        private Panel pnlCustomRules;
        private List<TextBox> dynamicTextBoxes = new List<TextBox>();

        public QuestionnaireForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Advanced Configuration Questionnaire";
            this.Size = new Size(420, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lblTitle = new Label { Text = "1. Select output format:", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(20, 15), Size = new Size(300, 20) };
            this.Controls.Add(lblTitle);

            GroupBox gb = new GroupBox { Text = "Output Mode", Location = new Point(20, 40), Size = new Size(360, 110) };
            this.Controls.Add(gb);

            rbFullSolution = new RadioButton { Text = "Print full solution grid", Location = new Point(15, 20), Size = new Size(150, 20), Checked = true };
            rbUkraine = new RadioButton { Text = "Ukraine", Location = new Point(15, 45), Size = new Size(80, 20) };
            rbEngland = new RadioButton { Text = "England", Location = new Point(100, 45), Size = new Size(80, 20) };
            rbFrance = new RadioButton { Text = "France", Location = new Point(185, 45), Size = new Size(80, 20) };
            rbGermany = new RadioButton { Text = "Germany", Location = new Point(15, 70), Size = new Size(80, 20) };
            rbSweden = new RadioButton { Text = "Sweden", Location = new Point(100, 70), Size = new Size(80, 20) };

            gb.Controls.AddRange(new Control[] { rbFullSolution, rbUkraine, rbEngland, rbFrance, rbGermany, rbSweden });

            Label lblRules = new Label { Text = "2. Configure Rules:", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(20, 160), Size = new Size(300, 20) };
            this.Controls.Add(lblRules);

            chkUseDefaults = new CheckBox { Text = "Load Default Variant 13 Rules", Location = new Point(20, 185), Size = new Size(300, 20), Checked = true };
            this.Controls.Add(chkUseDefaults);

            Label lblCount = new Label { Text = "How many custom rules do you want to write?", Location = new Point(20, 220), Size = new Size(250, 20) };
            this.Controls.Add(lblCount);

            // Dynamic Rule Counter
            nudRuleCount = new NumericUpDown { Location = new Point(275, 218), Size = new Size(50, 20), Minimum = 0, Maximum = 15, Value = 0 };
            nudRuleCount.ValueChanged += NudRuleCount_ValueChanged;
            this.Controls.Add(nudRuleCount);

            // Scrollable Panel to hold dynamic TextBoxes
            pnlCustomRules = new Panel { Location = new Point(20, 250), Size = new Size(360, 230), AutoScroll = true, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(pnlCustomRules);

            Button btnSubmit = new Button { Text = "Submit Questionnaire", Location = new Point(125, 500), Size = new Size(150, 40), Cursor = Cursors.Hand };
            btnSubmit.Click += BtnSubmit_Click;
            this.Controls.Add(btnSubmit);
        }

        // Event triggers whenever the user changes the number of rules
        private void NudRuleCount_ValueChanged(object sender, EventArgs e)
        {
            pnlCustomRules.Controls.Clear();
            dynamicTextBoxes.Clear();

            int count = (int)nudRuleCount.Value;
            int currentY = 10;

            for (int i = 0; i < count; i++)
            {
                Label lbl = new Label { Text = $"Rule {i + 1}:", Location = new Point(10, currentY + 3), Size = new Size(50, 20) };
                TextBox txt = new TextBox { Location = new Point(65, currentY), Size = new Size(260, 20) };

                pnlCustomRules.Controls.Add(lbl);
                pnlCustomRules.Controls.Add(txt);
                dynamicTextBoxes.Add(txt); // Keep track of the textbox to read its value later

                currentY += 30; // Move down for the next row
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Countries: England, France, Ukraine, Sweden, Germany");

            if (chkUseDefaults.Checked)
            {
                sb.AppendLine("Rule: no student received poetry of their own country");
                sb.AppendLine("Rule: France sent Germany poetry Sweden");
                sb.AppendLine("Rule: receiver of Ukraine did not send Germany");
                sb.AppendLine("Rule: student whose poetry Ukraine received sent Germany to student whose poetry Ukraine sent");
            }

            // Extract text from dynamically created textboxes
            foreach (var txt in dynamicTextBoxes)
            {
                if (!string.IsNullOrWhiteSpace(txt.Text))
                {
                    // Ensure the user text starts with "Rule: " so the parser doesn't crash
                    if (!txt.Text.StartsWith("Rule:", StringComparison.OrdinalIgnoreCase))
                    {
                        sb.AppendLine($"Rule: {txt.Text.Trim()}");
                    }
                    else
                    {
                        sb.AppendLine(txt.Text.Trim());
                    }
                }
            }

            string target = "full grid";
            if (rbUkraine.Checked) target = "Ukraine";
            else if (rbEngland.Checked) target = "England";
            else if (rbFrance.Checked) target = "France";
            else if (rbGermany.Checked) target = "Germany";
            else if (rbSweden.Checked) target = "Sweden";

            sb.AppendLine($"Question: {target}");

            ResultData = sb.ToString();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}