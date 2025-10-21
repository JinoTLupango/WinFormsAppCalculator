namespace WinFormsAppCalculator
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
            btn0 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn6 = new Button();
            btn9 = new Button();
            btn00 = new Button();
            btnA = new Button();
            btnEquals = new Button();
            btnClear = new Button();
            btnDivide = new Button();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnAC = new Button();
            btnPercent = new Button();
            txtDisplays = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btn0
            // 
            btn0.Location = new Point(118, 305);
            btn0.Name = "btn0";
            btn0.Size = new Size(50, 33);
            btn0.TabIndex = 0;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.BackColor = SystemColors.ControlLightLight;
            btn2.Location = new Point(118, 256);
            btn2.Name = "btn2";
            btn2.Size = new Size(50, 34);
            btn2.TabIndex = 1;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            // 
            // btn1
            // 
            btn1.BackColor = SystemColors.ControlLightLight;
            btn1.ForeColor = SystemColors.ActiveCaptionText;
            btn1.Location = new Point(42, 256);
            btn1.Name = "btn1";
            btn1.Size = new Size(50, 34);
            btn1.TabIndex = 2;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            // 
            // btn3
            // 
            btn3.BackColor = SystemColors.ControlLightLight;
            btn3.Location = new Point(192, 256);
            btn3.Name = "btn3";
            btn3.Size = new Size(48, 34);
            btn3.TabIndex = 3;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            // 
            // btn4
            // 
            btn4.BackColor = SystemColors.ControlLightLight;
            btn4.Location = new Point(42, 206);
            btn4.Name = "btn4";
            btn4.Size = new Size(50, 34);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            // 
            // btn5
            // 
            btn5.BackColor = SystemColors.ControlLightLight;
            btn5.Location = new Point(118, 206);
            btn5.Name = "btn5";
            btn5.Size = new Size(50, 34);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            // 
            // btn7
            // 
            btn7.BackColor = SystemColors.ControlLightLight;
            btn7.Location = new Point(42, 157);
            btn7.Name = "btn7";
            btn7.Size = new Size(50, 34);
            btn7.TabIndex = 6;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            // 
            // btn8
            // 
            btn8.BackColor = SystemColors.ControlLightLight;
            btn8.Location = new Point(118, 157);
            btn8.Name = "btn8";
            btn8.Size = new Size(50, 34);
            btn8.TabIndex = 7;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            // 
            // btn6
            // 
            btn6.BackColor = SystemColors.ControlLightLight;
            btn6.Location = new Point(192, 206);
            btn6.Name = "btn6";
            btn6.Size = new Size(48, 34);
            btn6.TabIndex = 8;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            // 
            // btn9
            // 
            btn9.BackColor = SystemColors.ControlLightLight;
            btn9.Location = new Point(192, 157);
            btn9.Name = "btn9";
            btn9.Size = new Size(48, 34);
            btn9.TabIndex = 9;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            // 
            // btn00
            // 
            btn00.Location = new Point(42, 305);
            btn00.Name = "btn00";
            btn00.Size = new Size(50, 33);
            btn00.TabIndex = 10;
            btn00.Text = "00";
            btn00.UseVisualStyleBackColor = true;
            // 
            // btnA
            // 
            btnA.Location = new Point(192, 305);
            btnA.Name = "btnA";
            btnA.Size = new Size(48, 33);
            btnA.TabIndex = 11;
            btnA.Text = ".";
            btnA.UseVisualStyleBackColor = true;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.FromArgb(255, 128, 0);
            btnEquals.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEquals.Location = new Point(265, 305);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(50, 33);
            btnEquals.TabIndex = 12;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(192, 110);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(48, 32);
            btnClear.TabIndex = 13;
            btnClear.Text = "Del";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDivide
            // 
            btnDivide.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDivide.Location = new Point(265, 110);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(50, 32);
            btnDivide.TabIndex = 14;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(265, 256);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(50, 34);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            btnSubtract.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubtract.Location = new Point(265, 206);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(50, 34);
            btnSubtract.TabIndex = 16;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            btnMultiply.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMultiply.Location = new Point(265, 157);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(50, 34);
            btnMultiply.TabIndex = 17;
            btnMultiply.Text = "x";
            btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnAC
            // 
            btnAC.Location = new Point(42, 110);
            btnAC.Name = "btnAC";
            btnAC.Size = new Size(50, 32);
            btnAC.TabIndex = 18;
            btnAC.Text = "AC";
            btnAC.UseVisualStyleBackColor = true;
            btnAC.Click += btnAC_Click;
            // 
            // btnPercent
            // 
            btnPercent.Location = new Point(118, 110);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(50, 32);
            btnPercent.TabIndex = 19;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            // 
            // txtDisplays
            // 
            txtDisplays.Location = new Point(57, 50);
            txtDisplays.Multiline = true;
            txtDisplays.Name = "txtDisplays";
            txtDisplays.Size = new Size(213, 39);
            txtDisplays.TabIndex = 20;
            txtDisplays.TextChanged += txtDisplays_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(209, 32);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 21;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(341, 387);
            Controls.Add(label1);
            Controls.Add(txtDisplays);
            Controls.Add(btnPercent);
            Controls.Add(btnAC);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(btnDivide);
            Controls.Add(btnClear);
            Controls.Add(btnEquals);
            Controls.Add(btnA);
            Controls.Add(btn00);
            Controls.Add(btn9);
            Controls.Add(btn6);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn0);
            Name = "Form1";
            Text = "CALCULATOR";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn0;
        private Button btn2;
        private Button btn1;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn7;
        private Button btn8;
        private Button btn6;
        private Button btn9;
        private Button btn00;
        private Button btnA;
        private Button btnEquals;
        private Button btnClear;
        private Button btnDivide;
        private Button btnAdd;
        private Button btnSubtract;
        private Button btnMultiply;
        private Button btnAC;
        private Button btnPercent;
        private TextBox txtDisplays;
        private Label label1;
    }
}
