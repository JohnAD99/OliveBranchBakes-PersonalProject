namespace OOPProject.Forms
{
    partial class CustomerOrderForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlAllergyNotice = new System.Windows.Forms.Panel();
            this.lblAllergyWarning = new System.Windows.Forms.Label();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lstMenu = new System.Windows.Forms.ListBox();
            this.lblItemDetails = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lblTrayTitle = new System.Windows.Forms.Label();
            this.lstTray = new System.Windows.Forms.ListBox();
            this.btnChangeQty = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblAllergyNotes = new System.Windows.Forms.Label();
            this.txtAllergyNotes = new System.Windows.Forms.TextBox();
            this.chkAllergyConfirmed = new System.Windows.Forms.CheckBox();
            this.lblPickup = new System.Windows.Forms.Label();
            this.dtpPickupDate = new System.Windows.Forms.DateTimePicker();
            this.cboPickupTime = new System.Windows.Forms.ComboBox();
            this.lblPickupInfo = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.pnlAllergyNotice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(30, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(191, 13);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Olive Branch Bakes - Place Your Order";
            // 
            // pnlAllergyNotice
            // 
            this.pnlAllergyNotice.Controls.Add(this.lblAllergyWarning);
            this.pnlAllergyNotice.Location = new System.Drawing.Point(30, 60);
            this.pnlAllergyNotice.Name = "pnlAllergyNotice";
            this.pnlAllergyNotice.Size = new System.Drawing.Size(920, 45);
            this.pnlAllergyNotice.TabIndex = 1;
            // 
            // lblAllergyWarning
            // 
            this.lblAllergyWarning.AutoSize = true;
            this.lblAllergyWarning.Location = new System.Drawing.Point(15, 12);
            this.lblAllergyWarning.Name = "lblAllergyWarning";
            this.lblAllergyWarning.Size = new System.Drawing.Size(391, 13);
            this.lblAllergyWarning.TabIndex = 2;
            this.lblAllergyWarning.Text = "Have a food allergy? Let us know below and our baker will take extra care with your order.";
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.AutoSize = true;
            this.lblMenuTitle.Location = new System.Drawing.Point(30, 125);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(83, 13);
            this.lblMenuTitle.TabIndex = 2;
            this.lblMenuTitle.Text = "On The Menu";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(240, 125);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(52, 17);
            this.lblCategory.TabIndex = 30;
            this.lblCategory.Text = "Browse:";
            // 
            // cboCategory
            // 
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Location = new System.Drawing.Point(298, 121);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(162, 25);
            this.cboCategory.TabIndex = 3;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            // 
            // lstMenu
            // 
            this.lstMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstMenu.FormattingEnabled = true;
            this.lstMenu.HorizontalScrollbar = true;
            this.lstMenu.ItemHeight = 20;
            this.lstMenu.Location = new System.Drawing.Point(30, 155);
            this.lstMenu.Name = "lstMenu";
            this.lstMenu.Size = new System.Drawing.Size(430, 244);
            this.lstMenu.TabIndex = 4;
            this.lstMenu.SelectedIndexChanged += new System.EventHandler(this.lstMenu_SelectedIndexChanged);
            // 
            // lblItemDetails
            // 
            this.lblItemDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDetails.Location = new System.Drawing.Point(30, 405);
            this.lblItemDetails.Name = "lblItemDetails";
            this.lblItemDetails.Size = new System.Drawing.Size(430, 50);
            this.lblItemDetails.TabIndex = 31;
            this.lblItemDetails.Text = "Select an item to see its description and allergens.";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(30, 470);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(26, 13);
            this.lblQuantity.TabIndex = 32;
            this.lblQuantity.Text = "Qty:";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQuantity.Location = new System.Drawing.Point(75, 466);
            this.numQuantity.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(70, 29);
            this.numQuantity.TabIndex = 5;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Location = new System.Drawing.Point(160, 460);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(300, 46);
            this.btnAddToCart.TabIndex = 6;
            this.btnAddToCart.Text = "+ Add To Tray";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // lblTrayTitle
            // 
            this.lblTrayTitle.AutoSize = true;
            this.lblTrayTitle.Location = new System.Drawing.Point(500, 125);
            this.lblTrayTitle.Name = "lblTrayTitle";
            this.lblTrayTitle.Size = new System.Drawing.Size(65, 13);
            this.lblTrayTitle.TabIndex = 33;
            this.lblTrayTitle.Text = "Your Tray";
            // 
            // lstTray
            // 
            this.lstTray.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstTray.FormattingEnabled = true;
            this.lstTray.HorizontalScrollbar = true;
            this.lstTray.ItemHeight = 20;
            this.lstTray.Location = new System.Drawing.Point(500, 155);
            this.lstTray.Name = "lstTray";
            this.lstTray.Size = new System.Drawing.Size(450, 144);
            this.lstTray.TabIndex = 7;
            this.lstTray.SelectedIndexChanged += new System.EventHandler(this.lstTray_SelectedIndexChanged);
            // 
            // btnChangeQty
            // 
            this.btnChangeQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeQty.Location = new System.Drawing.Point(500, 305);
            this.btnChangeQty.Name = "btnChangeQty";
            this.btnChangeQty.Size = new System.Drawing.Size(220, 36);
            this.btnChangeQty.TabIndex = 8;
            this.btnChangeQty.Text = "Change Qty Of Selected";
            this.btnChangeQty.UseVisualStyleBackColor = true;
            this.btnChangeQty.Click += new System.EventHandler(this.btnChangeQty_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Location = new System.Drawing.Point(730, 305);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(220, 36);
            this.btnRemove.TabIndex = 9;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblAllergyNotes
            // 
            this.lblAllergyNotes.AutoSize = true;
            this.lblAllergyNotes.Location = new System.Drawing.Point(500, 350);
            this.lblAllergyNotes.Name = "lblAllergyNotes";
            this.lblAllergyNotes.Size = new System.Drawing.Size(173, 13);
            this.lblAllergyNotes.TabIndex = 34;
            this.lblAllergyNotes.Text = "Allergies or special requests:";
            // 
            // txtAllergyNotes
            // 
            this.txtAllergyNotes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAllergyNotes.Location = new System.Drawing.Point(500, 372);
            this.txtAllergyNotes.MaxLength = 200;
            this.txtAllergyNotes.Multiline = true;
            this.txtAllergyNotes.Name = "txtAllergyNotes";
            this.txtAllergyNotes.Size = new System.Drawing.Size(450, 55);
            this.txtAllergyNotes.TabIndex = 10;
            // 
            // chkAllergyConfirmed
            // 
            this.chkAllergyConfirmed.AutoSize = true;
            this.chkAllergyConfirmed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllergyConfirmed.Location = new System.Drawing.Point(500, 432);
            this.chkAllergyConfirmed.Name = "chkAllergyConfirmed";
            this.chkAllergyConfirmed.Size = new System.Drawing.Size(362, 21);
            this.chkAllergyConfirmed.TabIndex = 11;
            this.chkAllergyConfirmed.Text = "Please have the baker double-check this order for allergens";
            this.chkAllergyConfirmed.UseVisualStyleBackColor = true;
            // 
            // lblPickup
            // 
            this.lblPickup.AutoSize = true;
            this.lblPickup.Location = new System.Drawing.Point(500, 465);
            this.lblPickup.Name = "lblPickup";
            this.lblPickup.Size = new System.Drawing.Size(115, 13);
            this.lblPickup.TabIndex = 35;
            this.lblPickup.Text = "When would you like to pick up?";
            // 
            // dtpPickupDate
            // 
            this.dtpPickupDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPickupDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPickupDate.CustomFormat = "ddd, MMM d, yyyy";
            this.dtpPickupDate.Location = new System.Drawing.Point(500, 488);
            this.dtpPickupDate.Name = "dtpPickupDate";
            this.dtpPickupDate.Size = new System.Drawing.Size(220, 27);
            this.dtpPickupDate.TabIndex = 12;
            this.dtpPickupDate.ValueChanged += new System.EventHandler(this.dtpPickupDate_ValueChanged);
            // 
            // cboPickupTime
            // 
            this.cboPickupTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPickupTime.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPickupTime.FormattingEnabled = true;
            this.cboPickupTime.Location = new System.Drawing.Point(730, 488);
            this.cboPickupTime.Name = "cboPickupTime";
            this.cboPickupTime.Size = new System.Drawing.Size(220, 28);
            this.cboPickupTime.TabIndex = 13;
            this.cboPickupTime.SelectedIndexChanged += new System.EventHandler(this.cboPickupTime_SelectedIndexChanged);
            // 
            // lblPickupInfo
            // 
            this.lblPickupInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPickupInfo.Location = new System.Drawing.Point(500, 525);
            this.lblPickupInfo.Name = "lblPickupInfo";
            this.lblPickupInfo.Size = new System.Drawing.Size(450, 90);
            this.lblPickupInfo.TabIndex = 36;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(30, 520);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(113, 13);
            this.lblSubtotal.TabIndex = 37;
            this.lblSubtotal.Text = "Estimated Total: $0.00";
            // 
            // btnBack
            // 
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(30, 630);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(170, 50);
            this.btnBack.TabIndex = 15;
            this.btnBack.Text = "Cancel";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProceed.Location = new System.Drawing.Point(780, 630);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Size = new System.Drawing.Size(170, 50);
            this.btnProceed.TabIndex = 14;
            this.btnProceed.Text = "Review Order >";
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // CustomerOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 700);
            this.Controls.Add(this.btnProceed);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.lblPickupInfo);
            this.Controls.Add(this.cboPickupTime);
            this.Controls.Add(this.dtpPickupDate);
            this.Controls.Add(this.lblPickup);
            this.Controls.Add(this.chkAllergyConfirmed);
            this.Controls.Add(this.txtAllergyNotes);
            this.Controls.Add(this.lblAllergyNotes);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnChangeQty);
            this.Controls.Add(this.lstTray);
            this.Controls.Add(this.lblTrayTitle);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblItemDetails);
            this.Controls.Add(this.lstMenu);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblMenuTitle);
            this.Controls.Add(this.pnlAllergyNotice);
            this.Controls.Add(this.lblHeader);
            this.Name = "CustomerOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Place an Order";
            this.pnlAllergyNotice.ResumeLayout(false);
            this.pnlAllergyNotice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlAllergyNotice;
        private System.Windows.Forms.Label lblAllergyWarning;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.ListBox lstMenu;
        private System.Windows.Forms.Label lblItemDetails;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblTrayTitle;
        private System.Windows.Forms.ListBox lstTray;
        private System.Windows.Forms.Button btnChangeQty;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblAllergyNotes;
        private System.Windows.Forms.TextBox txtAllergyNotes;
        private System.Windows.Forms.CheckBox chkAllergyConfirmed;
        private System.Windows.Forms.Label lblPickup;
        private System.Windows.Forms.DateTimePicker dtpPickupDate;
        private System.Windows.Forms.ComboBox cboPickupTime;
        private System.Windows.Forms.Label lblPickupInfo;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnProceed;
    }
}
