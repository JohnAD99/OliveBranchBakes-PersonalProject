namespace OOPProject.Forms
{
    partial class WelcomeForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnStartOrder = new System.Windows.Forms.Button();
            this.btnAdminPortal = new System.Windows.Forms.Button();
            this.btnProjectInfo = new System.Windows.Forms.Button();
            this.btnCustomerAccount = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(346, 47);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(101, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Olive Branch Bakes";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(316, 95);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(168, 13);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Fresh Cottage Breads and Sweets";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStartOrder
            // 
            this.btnStartOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartOrder.Location = new System.Drawing.Point(110, 210);
            this.btnStartOrder.Name = "btnStartOrder";
            this.btnStartOrder.Size = new System.Drawing.Size(260, 70);
            this.btnStartOrder.TabIndex = 2;
            this.btnStartOrder.Text = "Start Guest Order";
            this.btnStartOrder.UseVisualStyleBackColor = true;
            this.btnStartOrder.Click += new System.EventHandler(this.btnStartOrder_Click);
            // 
            // btnAdminPortal
            // 
            this.btnAdminPortal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminPortal.Location = new System.Drawing.Point(60, 430);
            this.btnAdminPortal.Name = "btnAdminPortal";
            this.btnAdminPortal.Size = new System.Drawing.Size(180, 45);
            this.btnAdminPortal.TabIndex = 4;
            this.btnAdminPortal.Text = "Staff Portal";
            this.btnAdminPortal.UseVisualStyleBackColor = true;
            this.btnAdminPortal.Click += new System.EventHandler(this.btnAdminPortal_Click);
            // 
            // btnProjectInfo
            // 
            this.btnProjectInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProjectInfo.Location = new System.Drawing.Point(540, 430);
            this.btnProjectInfo.Name = "btnProjectInfo";
            this.btnProjectInfo.Size = new System.Drawing.Size(180, 45);
            this.btnProjectInfo.TabIndex = 5;
            this.btnProjectInfo.Text = "About This Project";
            this.btnProjectInfo.UseVisualStyleBackColor = true;
            this.btnProjectInfo.Click += new System.EventHandler(this.btnProjectInfo_Click);
            // 
            // btnCustomerAccount
            // 
            this.btnCustomerAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerAccount.Location = new System.Drawing.Point(430, 210);
            this.btnCustomerAccount.Name = "btnCustomerAccount";
            this.btnCustomerAccount.Size = new System.Drawing.Size(260, 70);
            this.btnCustomerAccount.TabIndex = 6;
            this.btnCustomerAccount.Text = "Customer Sign In / Register";
            this.btnCustomerAccount.UseVisualStyleBackColor = true;
            this.btnCustomerAccount.Click += new System.EventHandler(this.btnCustomerAccount_Click);
            // 
            // WelcomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(784, 511);
            this.Controls.Add(this.btnCustomerAccount);
            this.Controls.Add(this.btnProjectInfo);
            this.Controls.Add(this.btnAdminPortal);
            this.Controls.Add(this.btnStartOrder);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Name = "WelcomeForm";
            this.Text = "Olive Branch Bakes - Welcome";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnStartOrder;
        private System.Windows.Forms.Button btnAdminPortal;
        private System.Windows.Forms.Button btnProjectInfo;
        private System.Windows.Forms.Button btnCustomerAccount;
    }
}