namespace OOPProject.Forms
{
    partial class AdminConsoleForm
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
            this.lblQueue = new System.Windows.Forms.Label();
            this.lstActiveOrders = new System.Windows.Forms.ListBox();
            this.btnMarkReady = new System.Windows.Forms.Button();
            this.btnAllergyFilter = new System.Windows.Forms.Button();
            this.btnResetQueue = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRunTests = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(257, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Olive Branch Bakes - Order Board";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(30, 55);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(243, 13);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Daily order queue with active allergen review flags";
            // 
            // lblQueue
            // 
            this.lblQueue.AutoSize = true;
            this.lblQueue.Location = new System.Drawing.Point(30, 95);
            this.lblQueue.Name = "lblQueue";
            this.lblQueue.Size = new System.Drawing.Size(133, 13);
            this.lblQueue.TabIndex = 2;
            this.lblQueue.Text = "Current Orders in Progress:";
            // 
            // lstActiveOrders
            // 
            this.lstActiveOrders.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstActiveOrders.FormattingEnabled = true;
            this.lstActiveOrders.HorizontalScrollbar = true;
            this.lstActiveOrders.ItemHeight = 17;
            this.lstActiveOrders.Location = new System.Drawing.Point(30, 125);
            this.lstActiveOrders.Name = "lstActiveOrders";
            this.lstActiveOrders.Size = new System.Drawing.Size(650, 395);
            this.lstActiveOrders.TabIndex = 3;
            // 
            // btnMarkReady
            // 
            this.btnMarkReady.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkReady.Location = new System.Drawing.Point(710, 125);
            this.btnMarkReady.Name = "btnMarkReady";
            this.btnMarkReady.Size = new System.Drawing.Size(200, 50);
            this.btnMarkReady.TabIndex = 4;
            this.btnMarkReady.Text = "Move To Next Step";
            this.btnMarkReady.UseVisualStyleBackColor = true;
            this.btnMarkReady.Click += new System.EventHandler(this.btnMarkReady_Click);
            // 
            // btnAllergyFilter
            // 
            this.btnAllergyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllergyFilter.Location = new System.Drawing.Point(710, 195);
            this.btnAllergyFilter.Name = "btnAllergyFilter";
            this.btnAllergyFilter.Size = new System.Drawing.Size(200, 50);
            this.btnAllergyFilter.TabIndex = 5;
            this.btnAllergyFilter.Text = "Show Allergy Orders";
            this.btnAllergyFilter.UseVisualStyleBackColor = true;
            this.btnAllergyFilter.Click += new System.EventHandler(this.btnAllergyFilter_Click);
            // 
            // btnResetQueue
            // 
            this.btnResetQueue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetQueue.Location = new System.Drawing.Point(710, 265);
            this.btnResetQueue.Name = "btnResetQueue";
            this.btnResetQueue.Size = new System.Drawing.Size(200, 50);
            this.btnResetQueue.TabIndex = 6;
            this.btnResetQueue.Text = "Show All Orders";
            this.btnResetQueue.UseVisualStyleBackColor = true;
            this.btnResetQueue.Click += new System.EventHandler(this.btnResetQueue_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Location = new System.Drawing.Point(710, 485);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 50);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Location = new System.Drawing.Point(710, 335);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(200, 50);
            this.btnCancelOrder.TabIndex = 8;
            this.btnCancelOrder.Text = "Cancel This Order";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnRunTests
            // 
            this.btnRunTests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunTests.Location = new System.Drawing.Point(710, 405);
            this.btnRunTests.Name = "btnRunTests";
            this.btnRunTests.Size = new System.Drawing.Size(200, 50);
            this.btnRunTests.TabIndex = 9;
            this.btnRunTests.Text = "Run The Tests";
            this.btnRunTests.UseVisualStyleBackColor = true;
            this.btnRunTests.Click += new System.EventHandler(this.btnRunTests_Click);
            // 
            // AdminConsoleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 581);
            this.Controls.Add(this.btnRunTests);
            this.Controls.Add(this.btnCancelOrder);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnResetQueue);
            this.Controls.Add(this.btnAllergyFilter);
            this.Controls.Add(this.btnMarkReady);
            this.Controls.Add(this.lstActiveOrders);
            this.Controls.Add(this.lblQueue);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Name = "AdminConsoleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Admin Console";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblQueue;
        private System.Windows.Forms.ListBox lstActiveOrders;
        private System.Windows.Forms.Button btnMarkReady;
        private System.Windows.Forms.Button btnAllergyFilter;
        private System.Windows.Forms.Button btnResetQueue;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnRunTests;
        private System.Windows.Forms.Button btnCancelOrder;
    }
}