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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            txtEmail.Focus();
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {

            if (cbShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            } else
            {
                txtPassword.UseSystemPasswordChar = true;
            }

        }

        public void VerifyEmailPass(string _email, string _pass)
        {

            var hasher = new PasswordHasher<string>();

            string senhaHash = hasher.HashPassword(null, txtPassword.Text);

            try
            {

                if (!_email.Equals("") || _pass.Equals("")) // Verifica se os campos estão vazios
                {

                    if (_email.Contains("@") && _email.EndsWith(".com")) // Verifica se contem @ e termina com .com
                    {

                        if (_pass.Length >= 5) // Verifica se a senha é maior que 8 caracteres
                        {

                            try
                            {

                                //Fazer conexão com banco para conferir se existe
                                using (SqlConnection conn = new SqlConnection(Conn.StrCon))
                                {
                                    conn.Open();

                                    string sql = "SELECT Email, Password FROM dbo.People WHERE Email = @email";
                                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                                    {
                                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                                        using (SqlDataReader reader = cmd.ExecuteReader())
                                        {
                                            if (reader.Read())
                                            {
                                                string email = reader["Email"].ToString();
                                                string senha = reader["Password"].ToString();

                                                var verifHash = hasher.VerifyHashedPassword(null, senha, txtPassword.Text);

                                                if(verifHash == PasswordVerificationResult.Success && txtEmail.Text == email)
                                                {
                                                    Restaurants restaurantsForm = new Restaurants();
                                                    this.Hide();
                                                    restaurantsForm.Show();
                                                }
                                                else
                                                {
                                                    MessageBox.Show("Email e senha não compativeis", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                                }
                                            }
                                        }
                                    }
                                }

                            } catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            
                        }
                        else
                        {
                            MessageBox.Show("Senha com menos de 8 caracteres", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    else
                    {
                        MessageBox.Show("Campo de email não contem @ e/ou .com", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
                else
                {
                    MessageBox.Show("Campo de email e/ou senha vazio(s)", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void lkRegisterNow_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register registerForm = new Register();
            this.Hide();
            registerForm.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                VerifyEmailPass(txtEmail.Text, txtPassword.Text);
                Properties.Settings.Default.IsLogged = true;
                Properties.Settings.Default.Token = "usuario";
                Properties.Settings.Default.Save();

            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbKeep_CheckedChanged(object sender, EventArgs e)
        {
            var hashed = new PasswordHasher<string>();

            string senhaHash = hashed.HashPassword(null, txtPassword.Text);

            try
            {
                if (cbKeep.Checked)
                {
                    using (SqlConnection conn = new SqlConnection(Conn.StrCon))
                    {
                        conn.Open();

                        string sql = "SELECT Email FROM dbo.People WHERE Password = @senha";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@senha", senhaHash);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string email = reader["Email"].ToString();

                                    txtEmail.Text = email;
                                } else
                                {
                                    MessageBox.Show("Não foi possivel encontrar um email com essa senha");
                                    cbKeep.Checked = false;
                                }
                            }
                        }
                    }
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            
        }
    }
}
