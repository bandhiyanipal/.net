using System;
using System.Text;
using System.Windows.Forms;

namespace PasswordGenerator
{
    public partial class form : Form
    {
        private Random random = new Random();

        public form()
        {
            InitializeComponent();
            rbMedium.Checked = true; // Default to medium password
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            txtPassword.Text = GeneratePassword();
        }

        private string GeneratePassword()
        {
            string lowerCase = "abcdefghijklmnopqrstuvwxyz";
            string upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numbers = "0123456789";
            string symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            string charPool = lowerCase + upperCase + numbers + symbols;
            int length = 8; // Default for Weak

            if (rbMedium.Checked)
            {
                length = 12;
            }
            else if (rbStrong.Checked)
            {
                length = 16;
            }

            StringBuilder password = new StringBuilder();
            
            // Guarantee at least one character of each type
            password.Append(lowerCase[random.Next(lowerCase.Length)]);
            password.Append(upperCase[random.Next(upperCase.Length)]);
            password.Append(numbers[random.Next(numbers.Length)]);
            password.Append(symbols[random.Next(symbols.Length)]);
            
            // Fill the rest randomly
            while (password.Length < length)
            {
                password.Append(charPool[random.Next(charPool.Length)]);
            }

            // Shuffle the characters in the password 
            char[] passwordArray = password.ToString().ToCharArray();
            for (int i = 0; i < passwordArray.Length; i++)
            {
                int swapIndex = random.Next(passwordArray.Length);
                char temp = passwordArray[i];
                passwordArray[i] = passwordArray[swapIndex];
                passwordArray[swapIndex] = temp;
            }

            string randomPart = new string(passwordArray);
            if (!string.IsNullOrEmpty(txtNamePrefix.Text))
            {
                int insertIndex = random.Next(randomPart.Length + 1);
                return randomPart.Insert(insertIndex, txtNamePrefix.Text);
            }
            return randomPart;
        }
    }
}
