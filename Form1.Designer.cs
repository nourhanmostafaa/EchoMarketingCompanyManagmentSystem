namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label4 = new Label();
            groupBox1 = new GroupBox();
            txtGmail = new TextBox();
            labelClientMail = new Label();
            txtPhoneNumber = new TextBox();
            labelPhoneNumber = new Label();
            txtClientName = new TextBox();
            labelClientName = new Label();
            groupBox2 = new GroupBox();
            textBox4 = new TextBox();
            labelMoreDetails = new Label();
            comboServiceType = new ComboBox();
            labelServiceType = new Label();
            groupBox3 = new GroupBox();
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            lblFinalPrice = new Label();
            labelFinalPrice = new Label();
            txtPromoCode = new TextBox();
            lablePromoCode = new Label();
            numericUpDown1 = new NumericUpDown();
            labelBudget = new Label();
            btnSave = new Button();
            btnExit = new Button();
            errorProvider1 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Bisque;
            label4.Location = new Point(12, 9);
            label4.Name = "label4";
            label4.Size = new Size(337, 56);
            label4.TabIndex = 3;
            label4.Text = "Application Form";
            label4.Click += label4_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtGmail);
            groupBox1.Controls.Add(labelClientMail);
            groupBox1.Controls.Add(txtPhoneNumber);
            groupBox1.Controls.Add(labelPhoneNumber);
            groupBox1.Controls.Add(txtClientName);
            groupBox1.Controls.Add(labelClientName);
            groupBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Snow;
            groupBox1.Location = new Point(12, 118);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(459, 210);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Customer Information";
            // 
            // txtGmail
            // 
            txtGmail.Location = new Point(174, 132);
            txtGmail.Name = "txtGmail";
            txtGmail.Size = new Size(207, 33);
            txtGmail.TabIndex = 5;
            // 
            // labelClientMail
            // 
            labelClientMail.Location = new Point(6, 135);
            labelClientMail.Name = "labelClientMail";
            labelClientMail.Size = new Size(136, 27);
            labelClientMail.TabIndex = 4;
            labelClientMail.Text = "Gmail :";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(174, 90);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(208, 33);
            txtPhoneNumber.TabIndex = 3;
            txtPhoneNumber.TextChanged += textBox2_TextChanged;
            txtPhoneNumber.KeyPress += textBox2_KeyPress;
            // 
            // labelPhoneNumber
            // 
            labelPhoneNumber.Location = new Point(6, 93);
            labelPhoneNumber.Name = "labelPhoneNumber";
            labelPhoneNumber.Size = new Size(160, 32);
            labelPhoneNumber.TabIndex = 2;
            labelPhoneNumber.Text = "Phone Number :";
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(174, 48);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(208, 33);
            txtClientName.TabIndex = 1;
            // 
            // labelClientName
            // 
            labelClientName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelClientName.Location = new Point(6, 51);
            labelClientName.Name = "labelClientName";
            labelClientName.Size = new Size(160, 30);
            labelClientName.TabIndex = 0;
            labelClientName.Text = "Client Name :";
            labelClientName.ClientSizeChanged += label1_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(labelMoreDetails);
            groupBox2.Controls.Add(comboServiceType);
            groupBox2.Controls.Add(labelServiceType);
            groupBox2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.Snow;
            groupBox2.Location = new Point(12, 334);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(459, 205);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Project Information";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(173, 95);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(208, 33);
            textBox4.TabIndex = 3;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // labelMoreDetails
            // 
            labelMoreDetails.Location = new Point(6, 98);
            labelMoreDetails.Name = "labelMoreDetails";
            labelMoreDetails.Size = new Size(136, 31);
            labelMoreDetails.TabIndex = 2;
            labelMoreDetails.Text = "More Details";
            // 
            // comboServiceType
            // 
            comboServiceType.FormattingEnabled = true;
            comboServiceType.Location = new Point(174, 40);
            comboServiceType.Name = "comboServiceType";
            comboServiceType.Size = new Size(208, 33);
            comboServiceType.TabIndex = 1;
            comboServiceType.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelServiceType
            // 
            labelServiceType.Location = new Point(6, 42);
            labelServiceType.Name = "labelServiceType";
            labelServiceType.Size = new Size(160, 31);
            labelServiceType.TabIndex = 0;
            labelServiceType.Text = "Service Type";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(panel2);
            groupBox3.Controls.Add(panel1);
            groupBox3.Controls.Add(lblFinalPrice);
            groupBox3.Controls.Add(labelFinalPrice);
            groupBox3.Controls.Add(txtPromoCode);
            groupBox3.Controls.Add(lablePromoCode);
            groupBox3.Controls.Add(numericUpDown1);
            groupBox3.Controls.Add(labelBudget);
            groupBox3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.Snow;
            groupBox3.Location = new Point(483, 197);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(443, 210);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "Price Details";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(144, 131);
            panel2.Name = "panel2";
            panel2.Size = new Size(296, 19);
            panel2.TabIndex = 7;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gold;
            label1.Location = new Point(1, 0);
            label1.Name = "label1";
            label1.Size = new Size(296, 19);
            label1.TabIndex = 10;
            label1.Text = "USE PROMO CODE ECHO10 TO GET 10% DISCOUNT";
            // 
            // panel1
            // 
            panel1.Location = new Point(144, 131);
            panel1.Name = "panel1";
            panel1.Size = new Size(0, 0);
            panel1.TabIndex = 6;
            // 
            // lblFinalPrice
            // 
            lblFinalPrice.AutoSize = true;
            lblFinalPrice.ForeColor = Color.Lime;
            lblFinalPrice.Location = new Point(198, 160);
            lblFinalPrice.Name = "lblFinalPrice";
            lblFinalPrice.Size = new Size(34, 25);
            lblFinalPrice.TabIndex = 5;
            lblFinalPrice.Text = "0$";
            lblFinalPrice.Click += label10_Click;
            // 
            // labelFinalPrice
            // 
            labelFinalPrice.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFinalPrice.ForeColor = Color.Snow;
            labelFinalPrice.Location = new Point(13, 148);
            labelFinalPrice.Name = "labelFinalPrice";
            labelFinalPrice.Size = new Size(189, 48);
            labelFinalPrice.TabIndex = 4;
            labelFinalPrice.Text = "Final Price =";
            // 
            // txtPromoCode
            // 
            txtPromoCode.Location = new Point(143, 98);
            txtPromoCode.Multiline = true;
            txtPromoCode.Name = "txtPromoCode";
            txtPromoCode.Size = new Size(100, 33);
            txtPromoCode.TabIndex = 3;
            txtPromoCode.Leave += txtPromoCode_Leave;
            // 
            // lablePromoCode
            // 
            lablePromoCode.Location = new Point(6, 101);
            lablePromoCode.Name = "lablePromoCode";
            lablePromoCode.Size = new Size(138, 30);
            lablePromoCode.TabIndex = 2;
            lablePromoCode.Text = "Promo Code : \r\n";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(89, 45);
            numericUpDown1.Maximum = new decimal(new int[] { 7000000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(154, 33);
            numericUpDown1.TabIndex = 1;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // labelBudget
            // 
            labelBudget.AutoSize = true;
            labelBudget.Location = new Point(6, 47);
            labelBudget.Name = "labelBudget";
            labelBudget.Size = new Size(77, 25);
            labelBudget.TabIndex = 0;
            labelBudget.Text = "Budget";
            labelBudget.Click += label7_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(224, 172, 105);
            btnSave.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(702, 475);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(155, 79);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.PaleTurquoise;
            btnExit.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(863, 499);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(111, 55);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click_1;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(986, 566);
            Controls.Add(btnExit);
            Controls.Add(btnSave);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label4;
        private GroupBox groupBox1;
        private Label labelClientName;
        private Label labelPhoneNumber;
        private TextBox txtClientName;
        private TextBox txtGmail;
        private Label labelClientMail;
        private TextBox txtPhoneNumber;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label labelServiceType;
        private Label labelMoreDetails;
        private ComboBox comboServiceType;
        private TextBox textBox4;
        private Label labelBudget;
        private NumericUpDown numericUpDown1;
        private TextBox txtPromoCode;
        private Label lablePromoCode;
        private Label labelFinalPrice;
        private Label lblFinalPrice;
        private Button btnSave;
        private Button btnExit;
        private Panel panel2;
        private Panel panel1;
        private Label label1;
        private ErrorProvider errorProvider1;
    }
}
