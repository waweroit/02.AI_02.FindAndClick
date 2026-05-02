namespace FindAndClick
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.TextBox txtTemplatePath;
        private System.Windows.Forms.Button btnSelectTemplate;
        private System.Windows.Forms.Label lblMinConfidence;
        private System.Windows.Forms.NumericUpDown nudMinConfidence;
        private System.Windows.Forms.Button btnSearchAndClick;
        private System.Windows.Forms.CheckBox chkHideWindow;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.TextBox txtFound;
        private System.Windows.Forms.TextBox txtConfidence;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtCenterX;
        private System.Windows.Forms.TextBox txtCenterY;
        private System.Windows.Forms.TextBox txtClicked;
        private System.Windows.Forms.Label lblFound;
        private System.Windows.Forms.Label lblConfidence;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblCenterX;
        private System.Windows.Forms.Label lblCenterY;
        private System.Windows.Forms.Label lblClicked;
        private System.Windows.Forms.RichTextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTemplate = new System.Windows.Forms.Label();
            txtTemplatePath = new System.Windows.Forms.TextBox();
            btnSelectTemplate = new System.Windows.Forms.Button();
            lblMinConfidence = new System.Windows.Forms.Label();
            nudMinConfidence = new System.Windows.Forms.NumericUpDown();
            btnSearchAndClick = new System.Windows.Forms.Button();
            chkHideWindow = new System.Windows.Forms.CheckBox();
            grpResult = new System.Windows.Forms.GroupBox();
            lblFound = new System.Windows.Forms.Label();
            txtFound = new System.Windows.Forms.TextBox();
            lblConfidence = new System.Windows.Forms.Label();
            txtConfidence = new System.Windows.Forms.TextBox();
            lblX = new System.Windows.Forms.Label();
            txtX = new System.Windows.Forms.TextBox();
            lblY = new System.Windows.Forms.Label();
            txtY = new System.Windows.Forms.TextBox();
            lblWidth = new System.Windows.Forms.Label();
            txtWidth = new System.Windows.Forms.TextBox();
            lblHeight = new System.Windows.Forms.Label();
            txtHeight = new System.Windows.Forms.TextBox();
            lblCenterX = new System.Windows.Forms.Label();
            txtCenterX = new System.Windows.Forms.TextBox();
            lblCenterY = new System.Windows.Forms.Label();
            txtCenterY = new System.Windows.Forms.TextBox();
            lblClicked = new System.Windows.Forms.Label();
            txtClicked = new System.Windows.Forms.TextBox();
            txtLog = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)nudMinConfidence).BeginInit();
            grpResult.SuspendLayout();
            SuspendLayout();
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(920, 720);
            Text = "FindAndClick";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            lblTemplate.AutoSize = true;
            lblTemplate.Location = new System.Drawing.Point(16, 18);
            lblTemplate.Text = "Template:";
            txtTemplatePath.Location = new System.Drawing.Point(16, 40);
            txtTemplatePath.Size = new System.Drawing.Size(630, 23);
            btnSelectTemplate.Location = new System.Drawing.Point(660, 38);
            btnSelectTemplate.Size = new System.Drawing.Size(220, 27);
            btnSelectTemplate.Text = "Wybierz template";
            btnSelectTemplate.Click += new System.EventHandler(btnSelectTemplate_Click);
            lblMinConfidence.AutoSize = true;
            lblMinConfidence.Location = new System.Drawing.Point(16, 78);
            lblMinConfidence.Text = "Min confidence:";
            nudMinConfidence.Location = new System.Drawing.Point(132, 76);
            nudMinConfidence.DecimalPlaces = 2;
            nudMinConfidence.Increment = new decimal(new int[] { 1, 0, 0, 0 }) / 100m;
            nudMinConfidence.Minimum = 0.10m;
            nudMinConfidence.Maximum = 1.00m;
            nudMinConfidence.Value = 0.85m;
            btnSearchAndClick.Location = new System.Drawing.Point(16, 114);
            btnSearchAndClick.Size = new System.Drawing.Size(220, 32);
            btnSearchAndClick.Text = "Szukaj i kliknij";
            btnSearchAndClick.Click += new System.EventHandler(btnSearchAndClick_Click);
            chkHideWindow.AutoSize = true;
            chkHideWindow.Location = new System.Drawing.Point(260, 120);
            chkHideWindow.Text = "Ukryj okno na czas wyszukiwania";
            chkHideWindow.Checked = true;
            grpResult.Location = new System.Drawing.Point(16, 160);
            grpResult.Size = new System.Drawing.Size(864, 220);
            grpResult.Text = "Wynik";
            lblFound.AutoSize = true;
            lblFound.Location = new System.Drawing.Point(18, 32);
            lblFound.Text = "Found";
            txtFound.Location = new System.Drawing.Point(120, 28);
            txtFound.ReadOnly = true;
            txtFound.Width = 100;
            lblConfidence.AutoSize = true;
            lblConfidence.Location = new System.Drawing.Point(18, 62);
            lblConfidence.Text = "Confidence";
            txtConfidence.Location = new System.Drawing.Point(120, 58);
            txtConfidence.ReadOnly = true;
            txtConfidence.Width = 100;
            lblX.AutoSize = true;
            lblX.Location = new System.Drawing.Point(18, 92);
            lblX.Text = "X";
            txtX.Location = new System.Drawing.Point(120, 88);
            txtX.ReadOnly = true;
            txtX.Width = 100;
            lblY.AutoSize = true;
            lblY.Location = new System.Drawing.Point(18, 122);
            lblY.Text = "Y";
            txtY.Location = new System.Drawing.Point(120, 118);
            txtY.ReadOnly = true;
            txtY.Width = 100;
            lblWidth.AutoSize = true;
            lblWidth.Location = new System.Drawing.Point(18, 152);
            lblWidth.Text = "Width";
            txtWidth.Location = new System.Drawing.Point(120, 148);
            txtWidth.ReadOnly = true;
            txtWidth.Width = 100;
            lblHeight.AutoSize = true;
            lblHeight.Location = new System.Drawing.Point(280, 32);
            lblHeight.Text = "Height";
            txtHeight.Location = new System.Drawing.Point(384, 28);
            txtHeight.ReadOnly = true;
            txtHeight.Width = 100;
            lblCenterX.AutoSize = true;
            lblCenterX.Location = new System.Drawing.Point(280, 62);
            lblCenterX.Text = "CenterX";
            txtCenterX.Location = new System.Drawing.Point(384, 58);
            txtCenterX.ReadOnly = true;
            txtCenterX.Width = 100;
            lblCenterY.AutoSize = true;
            lblCenterY.Location = new System.Drawing.Point(280, 92);
            lblCenterY.Text = "CenterY";
            txtCenterY.Location = new System.Drawing.Point(384, 88);
            txtCenterY.ReadOnly = true;
            txtCenterY.Width = 100;
            lblClicked.AutoSize = true;
            lblClicked.Location = new System.Drawing.Point(280, 122);
            lblClicked.Text = "Clicked";
            txtClicked.Location = new System.Drawing.Point(384, 118);
            txtClicked.ReadOnly = true;
            txtClicked.Width = 100;
            grpResult.Controls.AddRange(new System.Windows.Forms.Control[] { lblFound, txtFound, lblConfidence, txtConfidence, lblX, txtX, lblY, txtY, lblWidth, txtWidth, lblHeight, txtHeight, lblCenterX, txtCenterX, lblCenterY, txtCenterY, lblClicked, txtClicked });
            txtLog.Location = new System.Drawing.Point(16, 392);
            txtLog.Size = new System.Drawing.Size(864, 300);
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            Controls.AddRange(new System.Windows.Forms.Control[] { lblTemplate, txtTemplatePath, btnSelectTemplate, lblMinConfidence, nudMinConfidence, btnSearchAndClick, chkHideWindow, grpResult, txtLog });
            ((System.ComponentModel.ISupportInitialize)nudMinConfidence).EndInit();
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
