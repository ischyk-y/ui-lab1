namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnTheme;
        private System.Windows.Forms.Panel colorPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblQuestion = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnTheme = new System.Windows.Forms.Button();
            this.colorPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Survey PRO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            // PROGRESS
            lblProgress.Location = new System.Drawing.Point(720, 20);
            lblProgress.Font = new System.Drawing.Font("Segoe UI", 10);
            lblProgress.ForeColor = System.Drawing.Color.Gray;

            // QUESTION
            lblQuestion.Location = new System.Drawing.Point(200, 100);
            lblQuestion.Font = new System.Drawing.Font("Segoe UI", 18, System.Drawing.FontStyle.Bold);
            lblQuestion.AutoSize = true;

            // TEXTBOX
            txtAnswer.Location = new System.Drawing.Point(200, 170);
            txtAnswer.Width = 400;
            txtAnswer.Font = new System.Drawing.Font("Segoe UI", 12);
            txtAnswer.KeyPress += txtAnswer_KeyPress;

            // NEXT
            btnNext.Text = "Далі";
            btnNext.Location = new System.Drawing.Point(420, 300);
            btnNext.Click += btnNext_Click;

            // BACK
            btnBack.Text = "Назад";
            btnBack.Location = new System.Drawing.Point(260, 300);
            btnBack.Click += btnBack_Click;

            // THEME
            btnTheme.Text = "🌙";
            btnTheme.Location = new System.Drawing.Point(20, 20);
            btnTheme.Click += btnTheme_Click;

            // COLOR PANEL
            colorPanel.Location = new System.Drawing.Point(200, 170);
            colorPanel.Size = new System.Drawing.Size(400, 60);
            colorPanel.Visible = false;

            AddColors();

            // ADD CONTROLS
            this.Controls.Add(lblQuestion);
            this.Controls.Add(lblProgress);
            this.Controls.Add(txtAnswer);
            this.Controls.Add(btnNext);
            this.Controls.Add(btnBack);
            this.Controls.Add(btnTheme);
            this.Controls.Add(colorPanel);

            this.ResumeLayout(false);
        }

        private void AddColors()
        {
            string[] names = { "Red", "Green", "Blue", "Yellow", "Black" };
            System.Drawing.Color[] cols =
            {
                System.Drawing.Color.Red,
                System.Drawing.Color.Green,
                System.Drawing.Color.Blue,
                System.Drawing.Color.Yellow,
                System.Drawing.Color.Black
            };

            for (int i = 0; i < names.Length; i++)
            {
                Panel p = new Panel();
                p.Size = new System.Drawing.Size(50, 50);
                p.Location = new System.Drawing.Point(i * 70, 0);
                p.BackColor = cols[i];
                p.Tag = names[i];
                p.Cursor = System.Windows.Forms.Cursors.Hand;

                p.Click += Color_Click;

                colorPanel.Controls.Add(p);
            }
        }
    }
}