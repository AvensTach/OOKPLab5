using System;
using System.Drawing;
using System.Windows.Forms;
using OOKPLab5.InputStrategies;
using OOKPLab5.Logic;
using OOKPLab5.Models;

namespace OOKPLab5.UI
{
    public partial class MainForm : Form
    {
        private readonly IInferenceEngine _inferenceEngine;
        private ComboBox cmbInputType;
        private TextBox txtInput;
        private TextBox txtResult;

        public MainForm()
        {
            InitializeUI();
            _inferenceEngine = new PuzzleSolverFacade();
        }

        private void InitializeUI()
        {
            this.Text = "OOKP Lab 5 - Dynamic Logic Solver";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            cmbInputType = new ComboBox { Location = new Point(20, 20), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbInputType.Items.AddRange(new[] { "Text", "Voice", "Questionnaire" });
            cmbInputType.SelectedIndex = 0;
            this.Controls.Add(cmbInputType);

            Label lblHint = new Label { Text = "Enter Rules (for Text Mode):", Location = new Point(20, 55), Size = new Size(200, 15) };
            this.Controls.Add(lblHint);


            txtInput = new TextBox { Location = new Point(20, 75), Size = new Size(540, 110), Multiline = true, ScrollBars = ScrollBars.Vertical };
            txtInput.Text =
                "Countries: England, France, Ukraine, Sweden, Germany\r\n" +
                "Rule: no student received poetry of their own country\r\n" +
                "Rule: France sent Germany poetry Sweden\r\n" +
                "Rule: receiver of Ukraine did not send Germany\r\n" +
                "Rule: student whose poetry Ukraine received sent Germany to student whose poetry Ukraine sent\r\n" +
                "Question: full grid";
            this.Controls.Add(txtInput);

            Button btnSolve = new Button { Text = "Find Solution", Location = new Point(20, 190), Size = new Size(150, 35) };
            btnSolve.Click += BtnSolve_Click;
            this.Controls.Add(btnSolve);

            txtResult = new TextBox { Location = new Point(20, 240), Size = new Size(540, 200), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10) };
            this.Controls.Add(txtResult);
        }

        private void BtnSolve_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedType = cmbInputType.SelectedItem.ToString();
                string rawInput = txtInput.Text;

                if (selectedType == "Questionnaire")
                {
                    using (var qForm = new QuestionnaireForm())
                    {
                        if (qForm.ShowDialog() == DialogResult.OK) rawInput = qForm.ResultData;
                        else return;
                    }
                }

                IInputStrategy strategy = InputFactory.CreateStrategy(selectedType);
                PuzzleContext context = strategy.ProcessInput(rawInput);
                string answer = _inferenceEngine.GetAnswerToQuestion(context);

                txtResult.Text = answer;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}