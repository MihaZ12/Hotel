using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace Hotel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string connectionString = "Server=new connection;Database=Отель;User=root;Pwd=890675A_b";
        private void Form1_Load(object sender, EventArgs e)
        {


        }


        private void BtnLogin_Click(object sender, EventArgs e)
        {



            const string sql = "INSERT INTO users (username, password_hash) VALUES (@username, @passwordHash)";



        }
    }
}

