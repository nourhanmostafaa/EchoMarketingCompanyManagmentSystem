using System; 
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboServiceType.Items.Clear();

            comboServiceType.Items.Add("Facebook ads");
            comboServiceType.Items.Add("Tiktok ads");
            comboServiceType.Items.Add("Instagram reel");
            comboServiceType.Items.Add("Video production");
            comboServiceType.Items.Add("Product campaign");

            comboServiceType.SelectedIndex = -1;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDown1.Value < 7000)
            {

                errorProvider1.SetError(numericUpDown1, "$الميزانية يجب أن لا تقل عن 7000");
            }
            else
            {

                errorProvider1.SetError(numericUpDown1, "");
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool hasError = false;
            if (!hasError)
            {
                    
                string clientName = txtClientName.Text;
                string service = comboServiceType.Text;
                string finalPrice = lblFinalPrice.Text;
                string phoneNumber = txtPhoneNumber.Text;
                string gmail= txtGmail.Text;

               
                string message = "Client Name: " + clientName + "\n" +
                                 "Service Type: " + service + "\n" +
                                 "Phone: " + phoneNumber + "\n" +
                                 "Mail: " + gmail + "\n" +
                                 "----------------------------\n" +
                                 "Total Price: " + finalPrice;

                // 3. إظهار الرسالة
                MessageBox.Show(message, "Order Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            errorProvider1.Clear();
      
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                errorProvider1.SetError(txtClientName, "برجاء إدخال اسم العميل");
                hasError = true;
            }
            else if (txtClientName.Text.Any(char.IsDigit))
            {
                errorProvider1.SetError(txtClientName, "الاسم يجب أن يحتوي على حروف فقط");
                hasError = true;
            }



            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                errorProvider1.SetError(txtPhoneNumber, "برجاء إدخال رقم الهاتف");
                hasError = true;
            }


            if (string.IsNullOrWhiteSpace(txtGmail.Text))
            {
                errorProvider1.SetError(txtGmail, "برجاء إدخال البريد الإلكتروني");
                hasError = true;
            }
            else if (!txtGmail.Text.Contains("@"))
            {
                errorProvider1.SetError(txtGmail, "برجاء إدخال Gmail صحيح");
                hasError = true;
            }


            if (comboServiceType.SelectedIndex == -1) //
            {
                errorProvider1.SetError(comboServiceType, "برجاء اختيار المنصة");
                hasError = true;
            }


            if (hasError)
            {
                return;
            }


            MessageBox.Show("...تم التحقق من البيانات، جاري الحفظ");



            if (numericUpDown1.Value < 7000)
            {

                MessageBox.Show("عفواً، أقل ميزانية مسموح بها هي 7000$", "خطأ في البيانات",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);


                numericUpDown1.Value = 7000;
                return;
            }


            MessageBox.Show("!تم حفظ البيانات بنجاح");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtPromoCode_Leave(object sender, EventArgs e)
        {
            double basePrice = 0;
            switch (comboServiceType.Text)
            {
                case "Facebook ads": basePrice = 7000; break;
                case "Tiktok ads": basePrice = 9000; break;
                case "Instagram reel": basePrice = 10000; break;
                case "Video production": basePrice = 12000; break;
                case "Product campaign": basePrice = 15000; break;
            }
            if (txtPromoCode.Text == "ECHO10")
            {

                double finalPrice = basePrice * 0.9; 
                lblFinalPrice.Text = finalPrice.ToString() + " $ (PROMO APPLIED!)";
                lblFinalPrice.ForeColor = Color.Gold;
            }
            else if (!string.IsNullOrEmpty(txtPromoCode.Text))
            {
                lblFinalPrice.Text = basePrice.ToString() + " $";
                lblFinalPrice.ForeColor = Color.Lime;
                errorProvider1.SetError(txtPromoCode, "كود الخصم غير صحيح");
            }
        }
    }
}
