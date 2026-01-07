namespace CALIGUID_ABAD_FoodOrder
{
    partial class Form1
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
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.chkRoyalnaol = new System.Windows.Forms.CheckBox();
            this.chkCokenaol = new System.Windows.Forms.CheckBox();
            this.chkSpritenaol = new System.Windows.Forms.CheckBox();
            this.chkVeggiePizzanaol = new System.Windows.Forms.CheckBox();
            this.chkBagelPizzanaol = new System.Windows.Forms.CheckBox();
            this.chkPizzanaolAlTaglio = new System.Windows.Forms.CheckBox();
            this.chkGreekPizzanaol = new System.Windows.Forms.CheckBox();
            this.lblDrinks = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.radTakeOut = new System.Windows.Forms.RadioButton();
            this.lblDineInOrTakeOut = new System.Windows.Forms.Label();
            this.radDineIn = new System.Windows.Forms.RadioButton();
            this.cboPayment = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPIZZANAOL = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnRemoveAllItem = new System.Windows.Forms.Button();
            this.btnRemoveAnItem = new System.Windows.Forms.Button();
            this.lstListOfItems = new System.Windows.Forms.ListBox();
            this.lblListOfItems = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnClearAll
            // 
            this.btnClearAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.Firebrick;
            this.btnClearAll.Location = new System.Drawing.Point(242, 284);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(116, 59);
            this.btnClearAll.TabIndex = 59;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.ForeColor = System.Drawing.Color.Lime;
            this.btnConfirm.Location = new System.Drawing.Point(73, 284);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(116, 59);
            this.btnConfirm.TabIndex = 58;
            this.btnConfirm.Text = "Confirm";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // chkRoyalnaol
            // 
            this.chkRoyalnaol.AutoSize = true;
            this.chkRoyalnaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRoyalnaol.Location = new System.Drawing.Point(303, 216);
            this.chkRoyalnaol.Name = "chkRoyalnaol";
            this.chkRoyalnaol.Size = new System.Drawing.Size(98, 24);
            this.chkRoyalnaol.TabIndex = 57;
            this.chkRoyalnaol.Text = "Royalnaol";
            this.chkRoyalnaol.UseVisualStyleBackColor = true;
            // 
            // chkCokenaol
            // 
            this.chkCokenaol.AutoSize = true;
            this.chkCokenaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCokenaol.Location = new System.Drawing.Point(303, 193);
            this.chkCokenaol.Name = "chkCokenaol";
            this.chkCokenaol.Size = new System.Drawing.Size(95, 24);
            this.chkCokenaol.TabIndex = 56;
            this.chkCokenaol.Text = "Cokenaol";
            this.chkCokenaol.UseVisualStyleBackColor = true;
            // 
            // chkSpritenaol
            // 
            this.chkSpritenaol.AutoSize = true;
            this.chkSpritenaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSpritenaol.Location = new System.Drawing.Point(303, 170);
            this.chkSpritenaol.Name = "chkSpritenaol";
            this.chkSpritenaol.Size = new System.Drawing.Size(100, 24);
            this.chkSpritenaol.TabIndex = 55;
            this.chkSpritenaol.Text = "Spritenaol";
            this.chkSpritenaol.UseVisualStyleBackColor = true;
            // 
            // chkVeggiePizzanaol
            // 
            this.chkVeggiePizzanaol.AutoSize = true;
            this.chkVeggiePizzanaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkVeggiePizzanaol.Location = new System.Drawing.Point(33, 239);
            this.chkVeggiePizzanaol.Name = "chkVeggiePizzanaol";
            this.chkVeggiePizzanaol.Size = new System.Drawing.Size(150, 24);
            this.chkVeggiePizzanaol.TabIndex = 54;
            this.chkVeggiePizzanaol.Text = "Veggie Pizzanaol";
            this.chkVeggiePizzanaol.UseVisualStyleBackColor = true;
            // 
            // chkBagelPizzanaol
            // 
            this.chkBagelPizzanaol.AutoSize = true;
            this.chkBagelPizzanaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBagelPizzanaol.Location = new System.Drawing.Point(33, 216);
            this.chkBagelPizzanaol.Name = "chkBagelPizzanaol";
            this.chkBagelPizzanaol.Size = new System.Drawing.Size(141, 24);
            this.chkBagelPizzanaol.TabIndex = 53;
            this.chkBagelPizzanaol.Text = "Bagel Pizzanaol";
            this.chkBagelPizzanaol.UseVisualStyleBackColor = true;
            // 
            // chkPizzanaolAlTaglio
            // 
            this.chkPizzanaolAlTaglio.AutoSize = true;
            this.chkPizzanaolAlTaglio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPizzanaolAlTaglio.Location = new System.Drawing.Point(33, 193);
            this.chkPizzanaolAlTaglio.Name = "chkPizzanaolAlTaglio";
            this.chkPizzanaolAlTaglio.Size = new System.Drawing.Size(160, 24);
            this.chkPizzanaolAlTaglio.TabIndex = 52;
            this.chkPizzanaolAlTaglio.Text = "Pizzanaol Al Taglio";
            this.chkPizzanaolAlTaglio.UseVisualStyleBackColor = true;
            // 
            // chkGreekPizzanaol
            // 
            this.chkGreekPizzanaol.AutoSize = true;
            this.chkGreekPizzanaol.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreekPizzanaol.Location = new System.Drawing.Point(33, 170);
            this.chkGreekPizzanaol.Name = "chkGreekPizzanaol";
            this.chkGreekPizzanaol.Size = new System.Drawing.Size(144, 24);
            this.chkGreekPizzanaol.TabIndex = 51;
            this.chkGreekPizzanaol.Text = "Greek Pizzanaol";
            this.chkGreekPizzanaol.UseVisualStyleBackColor = true;
            // 
            // lblDrinks
            // 
            this.lblDrinks.AutoSize = true;
            this.lblDrinks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrinks.Location = new System.Drawing.Point(300, 135);
            this.lblDrinks.Name = "lblDrinks";
            this.lblDrinks.Size = new System.Drawing.Size(58, 20);
            this.lblDrinks.TabIndex = 50;
            this.lblDrinks.Text = "Drinks:";
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.Location = new System.Drawing.Point(30, 135);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(53, 20);
            this.lblMenu.TabIndex = 49;
            this.lblMenu.Text = "Menu:";
            // 
            // radTakeOut
            // 
            this.radTakeOut.AutoSize = true;
            this.radTakeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radTakeOut.Location = new System.Drawing.Point(367, 101);
            this.radTakeOut.Name = "radTakeOut";
            this.radTakeOut.Size = new System.Drawing.Size(92, 24);
            this.radTakeOut.TabIndex = 48;
            this.radTakeOut.TabStop = true;
            this.radTakeOut.Text = "Take Out";
            this.radTakeOut.UseVisualStyleBackColor = true;
            // 
            // lblDineInOrTakeOut
            // 
            this.lblDineInOrTakeOut.AutoSize = true;
            this.lblDineInOrTakeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDineInOrTakeOut.Location = new System.Drawing.Point(287, 69);
            this.lblDineInOrTakeOut.Name = "lblDineInOrTakeOut";
            this.lblDineInOrTakeOut.Size = new System.Drawing.Size(154, 20);
            this.lblDineInOrTakeOut.TabIndex = 47;
            this.lblDineInOrTakeOut.Text = "Dine In Or Take Out:";
            // 
            // radDineIn
            // 
            this.radDineIn.AutoSize = true;
            this.radDineIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radDineIn.Location = new System.Drawing.Point(280, 101);
            this.radDineIn.Name = "radDineIn";
            this.radDineIn.Size = new System.Drawing.Size(78, 24);
            this.radDineIn.TabIndex = 46;
            this.radDineIn.TabStop = true;
            this.radDineIn.Text = "Dine In";
            this.radDineIn.UseVisualStyleBackColor = true;
            // 
            // cboPayment
            // 
            this.cboPayment.AccessibleRole = System.Windows.Forms.AccessibleRole.DropList;
            this.cboPayment.AllowDrop = true;
            this.cboPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPayment.FormattingEnabled = true;
            this.cboPayment.Items.AddRange(new object[] {
            "Cash",
            "GCash",
            "Credit Card"});
            this.cboPayment.Location = new System.Drawing.Point(101, 96);
            this.cboPayment.Name = "cboPayment";
            this.cboPayment.Size = new System.Drawing.Size(156, 28);
            this.cboPayment.TabIndex = 45;
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(101, 65);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(156, 26);
            this.txtName.TabIndex = 44;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayment.Location = new System.Drawing.Point(27, 101);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(75, 20);
            this.lblPayment.TabIndex = 43;
            this.lblPayment.Text = "Payment:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(27, 69);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(55, 20);
            this.lblName.TabIndex = 42;
            this.lblName.Text = "Name:";
            // 
            // lblPIZZANAOL
            // 
            this.lblPIZZANAOL.AutoSize = true;
            this.lblPIZZANAOL.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPIZZANAOL.Location = new System.Drawing.Point(236, 9);
            this.lblPIZZANAOL.Name = "lblPIZZANAOL";
            this.lblPIZZANAOL.Size = new System.Drawing.Size(175, 31);
            this.lblPIZZANAOL.TabIndex = 41;
            this.lblPIZZANAOL.Text = "PIZZANAOL";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.btnExit.Location = new System.Drawing.Point(576, 349);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 29);
            this.btnExit.TabIndex = 40;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnRemoveAllItem
            // 
            this.btnRemoveAllItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveAllItem.ForeColor = System.Drawing.Color.Red;
            this.btnRemoveAllItem.Location = new System.Drawing.Point(501, 310);
            this.btnRemoveAllItem.Name = "btnRemoveAllItem";
            this.btnRemoveAllItem.Size = new System.Drawing.Size(150, 33);
            this.btnRemoveAllItem.TabIndex = 39;
            this.btnRemoveAllItem.Text = "Remove all Item";
            this.btnRemoveAllItem.UseVisualStyleBackColor = true;
            this.btnRemoveAllItem.Click += new System.EventHandler(this.btnRemoveAllItem_Click);
            // 
            // btnRemoveAnItem
            // 
            this.btnRemoveAnItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveAnItem.ForeColor = System.Drawing.Color.Red;
            this.btnRemoveAnItem.Location = new System.Drawing.Point(501, 271);
            this.btnRemoveAnItem.Name = "btnRemoveAnItem";
            this.btnRemoveAnItem.Size = new System.Drawing.Size(150, 33);
            this.btnRemoveAnItem.TabIndex = 38;
            this.btnRemoveAnItem.Text = "Remove an Item";
            this.btnRemoveAnItem.UseVisualStyleBackColor = true;
            this.btnRemoveAnItem.Click += new System.EventHandler(this.btnRemoveAnItem_Click);
            // 
            // lstListOfItems
            // 
            this.lstListOfItems.FormattingEnabled = true;
            this.lstListOfItems.Location = new System.Drawing.Point(465, 45);
            this.lstListOfItems.Name = "lstListOfItems";
            this.lstListOfItems.Size = new System.Drawing.Size(203, 212);
            this.lstListOfItems.TabIndex = 37;
            // 
            // lblListOfItems
            // 
            this.lblListOfItems.AutoSize = true;
            this.lblListOfItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListOfItems.Location = new System.Drawing.Point(525, 19);
            this.lblListOfItems.Name = "lblListOfItems";
            this.lblListOfItems.Size = new System.Drawing.Size(100, 20);
            this.lblListOfItems.TabIndex = 36;
            this.lblListOfItems.Text = "List of Items:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(671, 450);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.chkRoyalnaol);
            this.Controls.Add(this.chkCokenaol);
            this.Controls.Add(this.chkSpritenaol);
            this.Controls.Add(this.chkVeggiePizzanaol);
            this.Controls.Add(this.chkBagelPizzanaol);
            this.Controls.Add(this.chkPizzanaolAlTaglio);
            this.Controls.Add(this.chkGreekPizzanaol);
            this.Controls.Add(this.lblDrinks);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.radTakeOut);
            this.Controls.Add(this.lblDineInOrTakeOut);
            this.Controls.Add(this.radDineIn);
            this.Controls.Add(this.cboPayment);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblPIZZANAOL);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRemoveAllItem);
            this.Controls.Add(this.btnRemoveAnItem);
            this.Controls.Add(this.lstListOfItems);
            this.Controls.Add(this.lblListOfItems);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.CheckBox chkRoyalnaol;
        private System.Windows.Forms.CheckBox chkCokenaol;
        private System.Windows.Forms.CheckBox chkSpritenaol;
        private System.Windows.Forms.CheckBox chkVeggiePizzanaol;
        private System.Windows.Forms.CheckBox chkBagelPizzanaol;
        private System.Windows.Forms.CheckBox chkPizzanaolAlTaglio;
        private System.Windows.Forms.CheckBox chkGreekPizzanaol;
        private System.Windows.Forms.Label lblDrinks;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.RadioButton radTakeOut;
        private System.Windows.Forms.Label lblDineInOrTakeOut;
        private System.Windows.Forms.RadioButton radDineIn;
        private System.Windows.Forms.ComboBox cboPayment;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPIZZANAOL;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRemoveAllItem;
        private System.Windows.Forms.Button btnRemoveAnItem;
        private System.Windows.Forms.ListBox lstListOfItems;
        private System.Windows.Forms.Label lblListOfItems;
    }
}

