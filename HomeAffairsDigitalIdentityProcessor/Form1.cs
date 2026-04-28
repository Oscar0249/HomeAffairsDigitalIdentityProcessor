using System;
using System.Windows.Forms;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        private CitizenProfile? profile;

        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Citizen");
            comboBox1.Items.Add("Permanent Resident");
            comboBox1.Items.Add("Visitor");

            comboBox1.SelectedIndex = 0;
        }

        // Validate Button
        private void btnValidate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("ID Number is required.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select citizenship status.");
                return;
            }

            string status = comboBox1.SelectedItem.ToString();

            profile = new CitizenProfile(name, id, status);

            lblResult.Text = profile.ValidateID();
        }

        // Generate Profile Button
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (profile == null)
            {
                MessageBox.Show("Please validate ID first.");
                return;
            }

            txtOutput.Text =
                "        Citizen Profile        \r\n" +
                $"Full Name: {profile.FullName}\r\n" +
                $"ID Number: {profile.IDNumber}\r\n" +
                $"Age: {profile.Age}\r\n" +
                $"Citizenship: {profile.CitizenshipStatus}\r\n" +
                $"Validation: {profile.ValidateID()}\r\n" +
                $"Processed On: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {



        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void txtOutput_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
