using ElementaryCellulaAutomata.Business.Constants;

namespace ElementaryCellulaAutomata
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
            btnDraw = new Button();
            panelOutcome = new Panel();
            tbGenerations = new TextBox();
            tbLenght = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            tbRule = new TextBox();
            cbFirstGenerationType = new ComboBox();
            SuspendLayout();
            // 
            // btnDraw
            // 
            btnDraw.Location = new Point(12, 12);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(75, 23);
            btnDraw.TabIndex = 0;
            btnDraw.Text = "Draw";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // panelOutcome
            // 
            panelOutcome.Location = new Point(12, 41);
            panelOutcome.Name = "panelOutcome";
            panelOutcome.Size = new Size(1239, 638);
            panelOutcome.TabIndex = 1;
            // 
            // tbGenerations
            // 
            tbGenerations.Location = new Point(376, 12);
            tbGenerations.Name = "tbGenerations";
            tbGenerations.Size = new Size(100, 23);
            tbGenerations.TabIndex = 2;
            tbGenerations.Text = "100";
            // 
            // tbLenght
            // 
            tbLenght.Location = new Point(527, 12);
            tbLenght.Name = "tbLenght";
            tbLenght.Size = new Size(100, 23);
            tbLenght.TabIndex = 3;
            tbLenght.Text = "200";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(483, 15);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 4;
            label1.Text = "lenght";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(300, 16);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 5;
            label2.Text = "Generations";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(209, 16);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 7;
            label3.Text = "rule";
            // 
            // tbRule
            // 
            tbRule.Location = new Point(242, 12);
            tbRule.Name = "tbRule";
            tbRule.Size = new Size(52, 23);
            tbRule.TabIndex = 6;
            tbRule.Text = "101";
            // 
            // cbFirstGenerationType
            // 
            cbFirstGenerationType.FormattingEnabled = true;
            cbFirstGenerationType.Items.AddRange(new object[] { Constants.Generation.Type.MiddlePoint, Constants.Generation.Type.Random });
            cbFirstGenerationType.Location = new Point(90, 11);
            cbFirstGenerationType.Name = "cbFirstGenerationType";
            cbFirstGenerationType.Size = new Size(112, 23);
            cbFirstGenerationType.TabIndex = 8;
            cbFirstGenerationType.Text = Constants.Generation.Type.Random;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1252, 691);
            Controls.Add(cbFirstGenerationType);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(tbRule);
            Controls.Add(label1);
            Controls.Add(tbLenght);
            Controls.Add(tbGenerations);
            Controls.Add(panelOutcome);
            Controls.Add(btnDraw);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDraw;
        private Panel panelOutcome;
        private TextBox tbGenerations;
        private TextBox tbLenght;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbRule;
        private ComboBox cbFirstGenerationType;
    }
}