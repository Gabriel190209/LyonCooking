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

namespace LyonCooking
{
    public partial class Restaurants : Form
    {
        public Restaurants()
        {
            InitializeComponent();
        }

        private void Restaurants_Load(object sender, EventArgs e)
        {
            var restaurants = SearchRestaurants();

            foreach (var i in restaurants)
            {
                flowLayoutPanel1.Controls.Add(CreateCard(i));

            }
        }

        List<Restaurant> SearchRestaurants()
        {
            List<Restaurant> lista = new List<Restaurant>();

            using (SqlConnection conn = new SqlConnection(Conn.StrCon))
            {
                conn.Open();

                string sql = "SELECT Name, Description FROM dbo.Restaurants";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Restaurant r = new Restaurant();
                            r.Name = reader["Name"].ToString();
                            r.Description = reader["Description"].ToString();

                            lista.Add(r);
                        }
                    }
                }
            }

            return lista;
        }

        Panel CreateCard(Restaurant r)
        {
            Panel card = new Panel()
            {
                Width = 670,
                Height = 150
            };

            Label foto = new Label();
            foto.Text = "FOTO";
            foto.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
            foto.Location = new Point(10, 40);

            Label nome = new Label();
            nome.Text = r.Name;
            nome.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            nome.Location = new Point(130, 10);
            nome.AutoSize = true;
            nome.Size = new Size(500, 0);
            nome.Cursor = Cursors.Hand;

            Label desc = new Label();
            desc.Text = r.Description;
            desc.Font = new Font("Segoe UI", 8);
            desc.Location = new Point(130, 40);
            desc.AutoSize = true;
            desc.Size = new Size(540, 0);

            card.Controls.Add(foto);
            card.Controls.Add(nome);
            card.Controls.Add(desc);

            nome.Click += (s, e) => {
                string restaurante = r.Name;
                txtSearch.Text = restaurante;
            };

            return card;
        }
    }
}
