namespace BudgetMate_WinForms
{
    partial class AboutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            pnlSidebar = new Panel();
            lblLogo = new Label();
            lblTagline = new Label();
            lblAboutTitle = new Label();
            lblDescription = new Label();
            pnlOurGoal = new Panel();
            lblOurGoalTitle = new Label();
            lblOurGoalDescription = new Label();
            lblMiniSlogan = new Label();
            picGrowth = new PictureBox();
            lblDevelopedBy = new Label();
            lblDeveloperNames = new Label();
            btnClose = new Button();
            pnlSidebar.SuspendLayout();
            pnlOurGoal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGrowth).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.MediumPurple;
            pnlSidebar.Controls.Add(picGrowth);
            pnlSidebar.Controls.Add(lblMiniSlogan);
            pnlSidebar.Controls.Add(lblTagline);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(357, 750);
            pnlSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLogo.ForeColor = SystemColors.ControlLightLight;
            lblLogo.Location = new Point(43, 36);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(280, 50);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "◈ BudgetMate";
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = Color.Transparent;
            lblTagline.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTagline.ForeColor = SystemColors.ControlLightLight;
            lblTagline.Location = new Point(21, 159);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(313, 31);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Smart money, better future.";
            // 
            // lblAboutTitle
            // 
            lblAboutTitle.AutoSize = true;
            lblAboutTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAboutTitle.ForeColor = Color.MidnightBlue;
            lblAboutTitle.Location = new Point(572, 29);
            lblAboutTitle.Name = "lblAboutTitle";
            lblAboutTitle.Size = new Size(423, 60);
            lblAboutTitle.TabIndex = 1;
            lblAboutTitle.Text = "About BudgetMate";
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDescription.ForeColor = Color.MidnightBlue;
            lblDescription.Location = new Point(457, 125);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(650, 92);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "BudgetMate is a simple and smart personal finance management application that helps users track their income, expenses, and savings.";
            // 
            // pnlOurGoal
            // 
            pnlOurGoal.BackColor = Color.MediumPurple;
            pnlOurGoal.Controls.Add(lblOurGoalDescription);
            pnlOurGoal.Controls.Add(lblOurGoalTitle);
            pnlOurGoal.Location = new Point(414, 231);
            pnlOurGoal.Name = "pnlOurGoal";
            pnlOurGoal.Size = new Size(751, 160);
            pnlOurGoal.TabIndex = 3;
            // 
            // lblOurGoalTitle
            // 
            lblOurGoalTitle.AutoSize = true;
            lblOurGoalTitle.BackColor = Color.Transparent;
            lblOurGoalTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblOurGoalTitle.ForeColor = Color.MidnightBlue;
            lblOurGoalTitle.Location = new Point(285, 19);
            lblOurGoalTitle.Name = "lblOurGoalTitle";
            lblOurGoalTitle.Size = new Size(134, 38);
            lblOurGoalTitle.TabIndex = 0;
            lblOurGoalTitle.Text = "Our Goal";
            // 
            // lblOurGoalDescription
            // 
            lblOurGoalDescription.BackColor = Color.MediumPurple;
            lblOurGoalDescription.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblOurGoalDescription.ForeColor = Color.MidnightBlue;
            lblOurGoalDescription.Location = new Point(3, 72);
            lblOurGoalDescription.Name = "lblOurGoalDescription";
            lblOurGoalDescription.Size = new Size(742, 65);
            lblOurGoalDescription.TabIndex = 1;
            lblOurGoalDescription.Text = "Our goal is to make personal finance management easier by helping users understand their spending habits and make better financial decisions.\r\n\r\n";
            // 
            // lblMiniSlogan
            // 
            lblMiniSlogan.AutoSize = true;
            lblMiniSlogan.BackColor = Color.Transparent;
            lblMiniSlogan.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblMiniSlogan.ForeColor = Color.White;
            lblMiniSlogan.Location = new Point(21, 384);
            lblMiniSlogan.Name = "lblMiniSlogan";
            lblMiniSlogan.Size = new Size(262, 31);
            lblMiniSlogan.TabIndex = 2;
            lblMiniSlogan.Text = "Track it. Plan it. Save it.";
            // 
            // picGrowth
            // 
            picGrowth.BackColor = Color.Transparent;
            picGrowth.Image = (Image)resources.GetObject("picGrowth.Image");
            picGrowth.Location = new Point(84, 231);
            picGrowth.Name = "picGrowth";
            picGrowth.Size = new Size(159, 124);
            picGrowth.SizeMode = PictureBoxSizeMode.Zoom;
            picGrowth.TabIndex = 3;
            picGrowth.TabStop = false;
            // 
            // lblDevelopedBy
            // 
            lblDevelopedBy.AutoSize = true;
            lblDevelopedBy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDevelopedBy.ForeColor = Color.DarkSlateBlue;
            lblDevelopedBy.Location = new Point(379, 448);
            lblDevelopedBy.Name = "lblDevelopedBy";
            lblDevelopedBy.Size = new Size(148, 28);
            lblDevelopedBy.TabIndex = 4;
            lblDevelopedBy.Text = "Developed By:";
            lblDevelopedBy.Click += lblDevelopedBy_Click;
            // 
            // lblDeveloperNames
            // 
            lblDeveloperNames.AutoSize = true;
            lblDeveloperNames.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDeveloperNames.ForeColor = Color.DarkSlateBlue;
            lblDeveloperNames.Location = new Point(533, 448);
            lblDeveloperNames.Name = "lblDeveloperNames";
            lblDeveloperNames.Size = new Size(114, 28);
            lblDeveloperNames.TabIndex = 5;
            lblDeveloperNames.Text = "Teufik,  Ali";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.MediumPurple;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnClose.Location = new Point(1059, 448);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 38);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(1183, 703);
            Controls.Add(btnClose);
            Controls.Add(lblDeveloperNames);
            Controls.Add(lblDevelopedBy);
            Controls.Add(pnlOurGoal);
            Controls.Add(lblDescription);
            Controls.Add(lblAboutTitle);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "About BudgetMate";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlOurGoal.ResumeLayout(false);
            pnlOurGoal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picGrowth).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblTagline;
        private Label lblAboutTitle;
        private Label lblDescription;
        private Panel pnlOurGoal;
        private Label lblOurGoalTitle;
        private Label lblOurGoalDescription;
        private Label lblMiniSlogan;
        private PictureBox picGrowth;
        private Label lblDevelopedBy;
        private Label lblDeveloperNames;
        private Button btnClose;
    }
}