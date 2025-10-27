using System.Text.RegularExpressions;

namespace PasswordChecker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text;

            if(password == "")
            {
                MessageBox.Show("Please enter your password.","Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(isValidPassword(password))
            {
                MessageBox.Show("Password is valid","Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Password is invalid", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool isValidPassword(string password) {

            if(password.Length < 8)
            {
                return false;
            }

            if(!password.Any(char.IsDigit))
            {
                return false;
            }

            if(!password.Any(char.IsUpper))
            {
                return false;
            }
            if (!password.Any(char.IsLower))
            {
                return false;
            }
            if(!Regex.IsMatch(password, @"[@#$%!*]"))
            {
                return false;
            }

            string[] weakPasswordList = { "123", "abc", "qwerty" };

            foreach(string s in weakPasswordList)
            {
                if (password.ToLower().Contains(s))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
