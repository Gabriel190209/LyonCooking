using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Identity;

namespace LyonCooking
{
    public partial class Register : Form
    {

        public Register()
        {
            InitializeComponent();
            cbCity.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCity.SelectedIndex = 25;  
        }

        public void InsertToDatabase(string _name, string _email, string _pass, DateTime _data)
        {
            using (SqlConnection conn = new SqlConnection(Conn.StrCon))
            {
                conn.Open();

                string sql = "INSERT INTO dbo.People(Name, Email, Password, Birthday) VALUES(@nome, @email, @senha, @data)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nome", _name);
                    cmd.Parameters.AddWithValue("@email", _email);
                    cmd.Parameters.AddWithValue("@senha", _pass);
                    cmd.Parameters.AddWithValue("@data", _data.Date);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            DateTime data = dtpBirth.Value;
            var hashed = new PasswordHasher<string>();
            string senhaHash = hashed.HashPassword(null, txtCPassword.Text);

            try
            {
                if (!string.IsNullOrEmpty(txtName.Text)
                && !string.IsNullOrEmpty(txtCEP.Text) && !string.IsNullOrEmpty(txtCPF.Text) && !string.IsNullOrEmpty(txtCEmail.Text)
                && !string.IsNullOrEmpty(txtCPassword.Text) && !string.IsNullOrEmpty(txtCCPassword.Text))
                {
                    if (ckbTerms.Checked)
                    {
                        if (txtCPassword.Text.Length >= 5)
                        {
                            if (txtCCPassword.Text == txtCPassword.Text)
                            {
                                using (SqlConnection conn = new SqlConnection(Conn.StrCon))
                                {
                                    conn.Open();

                                    string sql = "SELECT Name FROM dbo.People WHERE Name = @nome AND BirthDay = @birthday AND Email = @email AND Password = @senha";

                                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@nome", txtName.Text);
                                        cmd.Parameters.AddWithValue("@birthday", data.Date);
                                        cmd.Parameters.AddWithValue("@email", txtCEmail.Text);
                                        cmd.Parameters.AddWithValue("@senha", senhaHash);

                                        using (SqlDataReader reader = cmd.ExecuteReader())
                                        {
                                            if(!reader.HasRows)
                                            {
                                                InsertToDatabase(txtName.Text, txtCEmail.Text, senhaHash, data.Date);
                                                Login loginPage = new Login();
                                                this.Hide();
                                                loginPage.Show();

                                            } else
                                            {
                                                MessageBox.Show("Foi encontrado duplicatas");
                                            }
                                        }

                                    }
                                }
                            }
                            else
                            {   
                                MessageBox.Show("Senha confirmada incorretamente");

                            }
                        }
                        else
                        {
                            MessageBox.Show("Senha com 5 caracteres minimos");

                        }
                    }
                    else
                    {
                        MessageBox.Show("Aceite os termos e condições");

                    }
                }
                else
                {
                    MessageBox.Show("Não podem haver campos vazios");
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
