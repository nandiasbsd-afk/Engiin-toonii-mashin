namespace Engiin_toonii_mashin
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            txtOperator = new TextBox();
            btnCalculator = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(812, 67);
            label1.TabIndex = 0;
            label1.Text = "Engiin toonii mashin";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNumber1
            // 
            txtNumber1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumber1.Location = new Point(200, 95);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(402, 47);
            txtNumber1.TabIndex = 1;
            txtNumber1.Text = "Enter Number 1";
            txtNumber1.TextAlign = HorizontalAlignment.Center;
            // 
            // txtNumber2
            // 
            txtNumber2.Font = new Font("Segoe UI", 15F);
            txtNumber2.Location = new Point(200, 180);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(402, 47);
            txtNumber2.TabIndex = 2;
            txtNumber2.Text = "Enter Number 2";
            txtNumber2.TextAlign = HorizontalAlignment.Center;
            // 
            // txtOperator
            // 
            txtOperator.Font = new Font("Segoe UI", 15F);
            txtOperator.Location = new Point(200, 264);
            txtOperator.Name = "txtOperator";
            txtOperator.Size = new Size(402, 47);
            txtOperator.TabIndex = 3;
            txtOperator.Text = "( +,-,*,/ )";
            txtOperator.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCalculator
            // 
            btnCalculator.Font = new Font("Segoe UI", 13F);
            btnCalculator.Location = new Point(200, 360);
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(402, 110);
            btnCalculator.TabIndex = 4;
            btnCalculator.Text = "Calculate";
            btnCalculator.UseVisualStyleBackColor = true;
            btnCalculator.Click += btnCalculator_Click;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 13F);
            lblResult.Location = new Point(200, 495);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(402, 98);
            lblResult.TabIndex = 5;
            lblResult.Text = "0";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(812, 659);
            Controls.Add(lblResult);
            Controls.Add(btnCalculator);
            Controls.Add(txtOperator);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "engiin toonii mashin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private TextBox txtOperator;
        private Button btnCalculator;
        private Label lblResult;
    }
}
