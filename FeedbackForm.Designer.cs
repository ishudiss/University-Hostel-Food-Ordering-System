namespace UniversityHostelFoodOrderingSystem
{
    partial class FeedbackForm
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
            this.FeedbackCategoryComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.FeedbackTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.OrderIdComboBox = new System.Windows.Forms.ComboBox();
            this.SubmitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FeedbackCategoryComboBox
            // 
            this.FeedbackCategoryComboBox.FormattingEnabled = true;
            this.FeedbackCategoryComboBox.Location = new System.Drawing.Point(198, 132);
            this.FeedbackCategoryComboBox.Name = "FeedbackCategoryComboBox";
            this.FeedbackCategoryComboBox.Size = new System.Drawing.Size(121, 21);
            this.FeedbackCategoryComboBox.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(84, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Feedback Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(84, 247);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Feedback";
            // 
            // FeedbackTextBox
            // 
            this.FeedbackTextBox.Location = new System.Drawing.Point(198, 244);
            this.FeedbackTextBox.Name = "FeedbackTextBox";
            this.FeedbackTextBox.Size = new System.Drawing.Size(100, 20);
            this.FeedbackTextBox.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(88, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Order ID";
            // 
            // OrderIdComboBox
            // 
            this.OrderIdComboBox.FormattingEnabled = true;
            this.OrderIdComboBox.Location = new System.Drawing.Point(198, 174);
            this.OrderIdComboBox.Name = "OrderIdComboBox";
            this.OrderIdComboBox.Size = new System.Drawing.Size(121, 21);
            this.OrderIdComboBox.TabIndex = 6;
            // 
            // SubmitButton
            // 
            this.SubmitButton.Location = new System.Drawing.Point(198, 314);
            this.SubmitButton.Name = "SubmitButton";
            this.SubmitButton.Size = new System.Drawing.Size(90, 23);
            this.SubmitButton.TabIndex = 7;
            this.SubmitButton.Text = "Submit";
            this.SubmitButton.UseVisualStyleBackColor = true;
            this.SubmitButton.Click += new System.EventHandler(this.SubmitButton_Click);
            // 
            // FeedbackForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SubmitButton);
            this.Controls.Add(this.OrderIdComboBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.FeedbackTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.FeedbackCategoryComboBox);
            this.Name = "FeedbackForm";
            this.Text = "FeedbackForm";
            this.Load += new System.EventHandler(this.FeedbackForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox FeedbackCategoryComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox FeedbackTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox OrderIdComboBox;
        private System.Windows.Forms.Button SubmitButton;
    }
}