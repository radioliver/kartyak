using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kartyak
{
    public partial class Form1 : Form
    {
        Image[] magyar = new Image[33];
        Image[] francia = new Image[53];
        List<int> m_index = new List<int>();
        List<int> f_index = new List<int>();
        Random rnd = new Random();


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            magyar[0] = Image.FromFile("back.png");
            francia[0] = Image.FromFile("back.png");
            f_hat_pic.Image = francia[0];
            f_hat_pic.SizeMode = PictureBoxSizeMode.StretchImage;
            m_hat_pic.Image = magyar[0];
            m_hat_pic.SizeMode = PictureBoxSizeMode.StretchImage;

            for (int i = 1; i < magyar.Length; i++)
            {
                
            }

            for (int i = 1; i < francia.Length; i++)
            {

            }

        }
    }
}
