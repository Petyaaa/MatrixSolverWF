namespace MatrixSolver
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
            components = new System.ComponentModel.Container();
            grpInputs = new GroupBox();
            btnClear = new Button();
            btnCalculate = new Button();
            txtScalar = new TextBox();
            v3 = new TextBox();
            v2 = new TextBox();
            v1 = new TextBox();
            m33 = new TextBox();
            m32 = new TextBox();
            m31 = new TextBox();
            m23 = new TextBox();
            m22 = new TextBox();
            m21 = new TextBox();
            m13 = new TextBox();
            m12 = new TextBox();
            m11 = new TextBox();
            lblScalar = new Label();
            lblVector = new Label();
            lblMatrix = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            grpResults = new GroupBox();
            txtOutput = new TextBox();
            grpInputs.SuspendLayout();
            grpResults.SuspendLayout();
            SuspendLayout();
            // 
            // grpInputs
            // 
            grpInputs.Controls.Add(btnClear);
            grpInputs.Controls.Add(btnCalculate);
            grpInputs.Controls.Add(txtScalar);
            grpInputs.Controls.Add(v3);
            grpInputs.Controls.Add(v2);
            grpInputs.Controls.Add(v1);
            grpInputs.Controls.Add(m33);
            grpInputs.Controls.Add(m32);
            grpInputs.Controls.Add(m31);
            grpInputs.Controls.Add(m23);
            grpInputs.Controls.Add(m22);
            grpInputs.Controls.Add(m21);
            grpInputs.Controls.Add(m13);
            grpInputs.Controls.Add(m12);
            grpInputs.Controls.Add(m11);
            grpInputs.Controls.Add(lblScalar);
            grpInputs.Controls.Add(lblVector);
            grpInputs.Controls.Add(lblMatrix);
            grpInputs.Font = new Font("Segoe UI", 10F);
            grpInputs.Location = new Point(20, 20);
            grpInputs.Name = "grpInputs";
            grpInputs.Size = new Size(360, 400);
            grpInputs.TabIndex = 0;
            grpInputs.TabStop = false;
            grpInputs.Text = "Vector Input";
            grpInputs.Enter += grpInputs_Enter;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gainsboro;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(150, 280);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(135, 38);
            btnClear.TabIndex = 17;
            btnClear.Text = "Reset Defaults";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.RoyalBlue;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(20, 280);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(115, 38);
            btnCalculate.TabIndex = 16;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtScalar
            // 
            txtScalar.Location = new Point(145, 222);
            txtScalar.Name = "txtScalar";
            txtScalar.Size = new Size(55, 25);
            txtScalar.TabIndex = 15;
            txtScalar.TextAlign = HorizontalAlignment.Center;
            // 
            // v3
            // 
            v3.Location = new Point(230, 155);
            v3.Name = "v3";
            v3.Size = new Size(65, 25);
            v3.TabIndex = 14;
            v3.TextAlign = HorizontalAlignment.Center;
            // 
            // v2
            // 
            v2.Location = new Point(230, 110);
            v2.Name = "v2";
            v2.Size = new Size(65, 25);
            v2.TabIndex = 13;
            v2.TextAlign = HorizontalAlignment.Center;
            // 
            // v1
            // 
            v1.Location = new Point(230, 65);
            v1.Name = "v1";
            v1.Size = new Size(65, 25);
            v1.TabIndex = 12;
            v1.TextAlign = HorizontalAlignment.Center;
            // 
            // m33
            // 
            m33.Location = new Point(150, 155);
            m33.Name = "m33";
            m33.Size = new Size(55, 25);
            m33.TabIndex = 11;
            m33.TextAlign = HorizontalAlignment.Center;
            // 
            // m32
            // 
            m32.Location = new Point(85, 155);
            m32.Name = "m32";
            m32.Size = new Size(55, 25);
            m32.TabIndex = 10;
            m32.TextAlign = HorizontalAlignment.Center;
            // 
            // m31
            // 
            m31.Location = new Point(20, 155);
            m31.Name = "m31";
            m31.Size = new Size(55, 25);
            m31.TabIndex = 9;
            m31.TextAlign = HorizontalAlignment.Center;
            // 
            // m23
            // 
            m23.Location = new Point(150, 110);
            m23.Name = "m23";
            m23.Size = new Size(55, 25);
            m23.TabIndex = 8;
            m23.TextAlign = HorizontalAlignment.Center;
            // 
            // m22
            // 
            m22.Location = new Point(85, 110);
            m22.Name = "m22";
            m22.Size = new Size(55, 25);
            m22.TabIndex = 7;
            m22.TextAlign = HorizontalAlignment.Center;
            // 
            // m21
            // 
            m21.Location = new Point(20, 110);
            m21.Name = "m21";
            m21.Size = new Size(55, 25);
            m21.TabIndex = 6;
            m21.TextAlign = HorizontalAlignment.Center;
            // 
            // m13
            // 
            m13.Location = new Point(150, 65);
            m13.Name = "m13";
            m13.Size = new Size(55, 25);
            m13.TabIndex = 5;
            m13.TextAlign = HorizontalAlignment.Center;
            // 
            // m12
            // 
            m12.Location = new Point(85, 65);
            m12.Name = "m12";
            m12.Size = new Size(55, 25);
            m12.TabIndex = 4;
            m12.TextAlign = HorizontalAlignment.Center;
            // 
            // m11
            // 
            m11.Location = new Point(20, 65);
            m11.Name = "m11";
            m11.Size = new Size(55, 25);
            m11.TabIndex = 3;
            m11.TextAlign = HorizontalAlignment.Center;
            // 
            // lblScalar
            // 
            lblScalar.AutoSize = true;
            lblScalar.Location = new Point(20, 225);
            lblScalar.Name = "lblScalar";
            lblScalar.Size = new Size(108, 19);
            lblScalar.TabIndex = 2;
            lblScalar.Text = "Scalar multiplier:";
            // 
            // lblVector
            // 
            lblVector.AutoSize = true;
            lblVector.Location = new Point(230, 35);
            lblVector.Name = "lblVector";
            lblVector.Size = new Size(97, 19);
            lblVector.TabIndex = 1;
            lblVector.Text = "Vector b (3x1):";
            // 
            // lblMatrix
            // 
            lblMatrix.AutoSize = true;
            lblMatrix.Location = new Point(20, 35);
            lblMatrix.Name = "lblMatrix";
            lblMatrix.Size = new Size(98, 19);
            lblMatrix.TabIndex = 0;
            lblMatrix.Text = "Matrix A (3x3):";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // grpResults
            // 
            grpResults.Controls.Add(txtOutput);
            grpResults.Location = new Point(400, 20);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(380, 400);
            grpResults.TabIndex = 1;
            grpResults.TabStop = false;
            grpResults.Text = "Results";
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.White;
            txtOutput.Font = new Font("Consolas", 10.5F);
            txtOutput.Location = new Point(15, 30);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(350, 350);
            txtOutput.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(804, 500);
            Controls.Add(grpResults);
            Controls.Add(grpInputs);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            Text = "Matrix Calculator 2026";
            grpInputs.ResumeLayout(false);
            grpInputs.PerformLayout();
            grpResults.ResumeLayout(false);
            grpResults.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpInputs;
        private Label lblMatrix;
        private TextBox m12;
        private TextBox m11;
        private Label lblScalar;
        private Label lblVector;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox v3;
        private TextBox v2;
        private TextBox v1;
        private TextBox m33;
        private TextBox m32;
        private TextBox m31;
        private TextBox m23;
        private TextBox m22;
        private TextBox m21;
        private TextBox m13;
        private TextBox txtScalar;
        private Button btnCalculate;
        private Button btnClear;
        private GroupBox grpResults;
        private TextBox txtOutput;
    }
}
