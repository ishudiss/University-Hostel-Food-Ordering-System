namespace UniversityHostelFoodOrderingSystem
{
    partial class StudentForm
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
            this.MealTypeComboBox = new System.Windows.Forms.ComboBox();
            this.MealSelectionLabel = new System.Windows.Forms.Label();
            this.CanteenLabel = new System.Windows.Forms.Label();
            this.CanteenComboBox = new System.Windows.Forms.ComboBox();
            this.DeliveryPlaceComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.MenuComboBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.QuantityTextBox = new System.Windows.Forms.TextBox();
            this.RoomNoTextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.FeedbackButton = new System.Windows.Forms.Button();
            this.PlaceOrderButton = new System.Windows.Forms.Button();
            this.LogoutButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MealTypeComboBox
            // 
            this.MealTypeComboBox.FormattingEnabled = true;
            this.MealTypeComboBox.Location = new System.Drawing.Point(273, 92);
            this.MealTypeComboBox.Name = "MealTypeComboBox";
            this.MealTypeComboBox.Size = new System.Drawing.Size(121, 21);
            this.MealTypeComboBox.TabIndex = 0;
            // 
            // MealSelectionLabel
            // 
            this.MealSelectionLabel.AutoSize = true;
            this.MealSelectionLabel.Location = new System.Drawing.Point(159, 95);
            this.MealSelectionLabel.Name = "MealSelectionLabel";
            this.MealSelectionLabel.Size = new System.Drawing.Size(77, 13);
            this.MealSelectionLabel.TabIndex = 1;
            this.MealSelectionLabel.Text = "Meal Selection";
            // 
            // CanteenLabel
            // 
            this.CanteenLabel.AutoSize = true;
            this.CanteenLabel.Location = new System.Drawing.Point(159, 130);
            this.CanteenLabel.Name = "CanteenLabel";
            this.CanteenLabel.Size = new System.Drawing.Size(47, 13);
            this.CanteenLabel.TabIndex = 2;
            this.CanteenLabel.Text = "Canteen";
            // 
            // CanteenComboBox
            // 
            this.CanteenComboBox.FormattingEnabled = true;
            this.CanteenComboBox.Location = new System.Drawing.Point(273, 130);
            this.CanteenComboBox.Name = "CanteenComboBox";
            this.CanteenComboBox.Size = new System.Drawing.Size(121, 21);
            this.CanteenComboBox.TabIndex = 3;
            // 
            // DeliveryPlaceComboBox
            // 
            this.DeliveryPlaceComboBox.FormattingEnabled = true;
            this.DeliveryPlaceComboBox.Location = new System.Drawing.Point(273, 167);
            this.DeliveryPlaceComboBox.Name = "DeliveryPlaceComboBox";
            this.DeliveryPlaceComboBox.Size = new System.Drawing.Size(121, 21);
            this.DeliveryPlaceComboBox.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(159, 170);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Delivery Location";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(159, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Menu Type";
            // 
            // MenuComboBox
            // 
            this.MenuComboBox.FormattingEnabled = true;
            this.MenuComboBox.Location = new System.Drawing.Point(273, 205);
            this.MenuComboBox.Name = "MenuComboBox";
            this.MenuComboBox.Size = new System.Drawing.Size(121, 21);
            this.MenuComboBox.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(160, 245);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Quantity";
            // 
            // QuantityTextBox
            // 
            this.QuantityTextBox.Location = new System.Drawing.Point(273, 242);
            this.QuantityTextBox.Name = "QuantityTextBox";
            this.QuantityTextBox.Size = new System.Drawing.Size(100, 20);
            this.QuantityTextBox.TabIndex = 9;
            // 
            // RoomNoTextBox
            // 
            this.RoomNoTextBox.Enabled = false;
            this.RoomNoTextBox.Location = new System.Drawing.Point(279, 301);
            this.RoomNoTextBox.Name = "RoomNoTextBox";
            this.RoomNoTextBox.Size = new System.Drawing.Size(100, 20);
            this.RoomNoTextBox.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(159, 308);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Room Number";
            // 
            // FeedbackButton
            // 
            this.FeedbackButton.Location = new System.Drawing.Point(145, 364);
            this.FeedbackButton.Name = "FeedbackButton";
            this.FeedbackButton.Size = new System.Drawing.Size(75, 23);
            this.FeedbackButton.TabIndex = 13;
            this.FeedbackButton.Text = "Feedback";
            this.FeedbackButton.UseVisualStyleBackColor = true;
            this.FeedbackButton.Click += new System.EventHandler(this.FeedbackButton_Click);
            // 
            // PlaceOrderButton
            // 
            this.PlaceOrderButton.Location = new System.Drawing.Point(262, 364);
            this.PlaceOrderButton.Name = "PlaceOrderButton";
            this.PlaceOrderButton.Size = new System.Drawing.Size(75, 23);
            this.PlaceOrderButton.TabIndex = 14;
            this.PlaceOrderButton.Text = "Place Order";
            this.PlaceOrderButton.UseVisualStyleBackColor = true;
            this.PlaceOrderButton.Click += new System.EventHandler(this.PlaceOrderButton_Click);
            // 
            // LogoutButton
            // 
            this.LogoutButton.Location = new System.Drawing.Point(368, 364);
            this.LogoutButton.Name = "LogoutButton";
            this.LogoutButton.Size = new System.Drawing.Size(75, 23);
            this.LogoutButton.TabIndex = 15;
            this.LogoutButton.Text = "Logout";
            this.LogoutButton.UseVisualStyleBackColor = true;
            this.LogoutButton.Click += new System.EventHandler(this.LogoutButton_Click);
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LogoutButton);
            this.Controls.Add(this.PlaceOrderButton);
            this.Controls.Add(this.FeedbackButton);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.RoomNoTextBox);
            this.Controls.Add(this.QuantityTextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.MenuComboBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DeliveryPlaceComboBox);
            this.Controls.Add(this.CanteenComboBox);
            this.Controls.Add(this.CanteenLabel);
            this.Controls.Add(this.MealSelectionLabel);
            this.Controls.Add(this.MealTypeComboBox);
            this.Name = "StudentForm";
            this.Text = "Student";
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox MealTypeComboBox;
        private System.Windows.Forms.Label MealSelectionLabel;
        private System.Windows.Forms.Label CanteenLabel;
        private System.Windows.Forms.ComboBox CanteenComboBox;
        private System.Windows.Forms.ComboBox DeliveryPlaceComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox MenuComboBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox QuantityTextBox;
        private System.Windows.Forms.TextBox RoomNoTextBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button FeedbackButton;
        private System.Windows.Forms.Button PlaceOrderButton;
        private System.Windows.Forms.Button LogoutButton;
    }
}