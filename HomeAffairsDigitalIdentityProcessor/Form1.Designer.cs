namespace HomeAffairsDigitalIdentityProcessor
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
            txtName = new TextBox();
            txtID = new TextBox();
            comboBox1 = new ComboBox();
            btnValidate = new Button();
            btnGenerate = new Button();
            lblResult = new Label();
            txtOutput = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(547, 60);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            // 
            // txtID
            // 
            txtID.Location = new Point(547, 110);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(527, 162);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 2;
            comboBox1.Click += Form1_Load;
            // 
            // btnValidate
            // 
            btnValidate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnValidate.ForeColor = SystemColors.ControlText;
            btnValidate.Location = new Point(559, 209);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(94, 29);
            btnValidate.TabIndex = 3;
            btnValidate.Text = "Validate ID";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.Location = new Point(537, 373);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(135, 29);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Generate profile\r\n";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.Green;
            lblResult.Location = new Point(265, 9);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(446, 31);
            lblResult.TabIndex = 5;
            lblResult.Text = "Home Affairs Digital Identity Proccessor";
            lblResult.Click += label1_Click;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(450, 253);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(261, 103);
            txtOutput.TabIndex = 6;
            txtOutput.Click += txtOutput_TextChanged;
            txtOutput.TextChanged += txtOutput_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(421, 63);
            label1.Name = "label1";
            label1.Size = new Size(128, 20);
            label1.TabIndex = 7;
            label1.Text = "Enter your Name";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(421, 113);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 8;
            label2.Text = "Enter your ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(351, 165);
            label4.Name = "label4";
            label4.Size = new Size(174, 20);
            label4.TabIndex = 10;
            label4.Text = "Choose your citizenship";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SandyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtOutput);
            Controls.Add(lblResult);
            Controls.Add(btnGenerate);
            Controls.Add(btnValidate);
            Controls.Add(comboBox1);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtID;
        private ComboBox comboBox1;
        private Button btnValidate;
        private Button btnGenerate;
        private Label lblResult;
        private TextBox txtOutput;
        private Label label1;
        private Label label2;
        private Label label4;
    }
}
