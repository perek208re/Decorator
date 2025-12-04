using Decorator.Decorator;
using Decorator.Decorator.real;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Decorator
{
    public partial class Form1 : Form
    {
        private Dish cur;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetOrder();
        }
        private void ResetOrder()
        {
            Dish d = new Plate();
            d = new Stake(d);
            cur = d;
            UpdateUI();
            btAddPotato.Enabled = true;
            btAddSauce.Enabled = true;
        }

        private void UpdateUI()
        {
            textBox1.Text = cur.GetInfo();
            lbPrice.Text = $"{cur.GetCost()} грн";
            ShowDishImage();
        }

        private void btReset_Click(object sender, EventArgs e)
        {
            ResetOrder();
        }
        private void btAddPotato_Click(object sender, EventArgs e)
        {
            cur = new FriedPotatoes(cur);
            UpdateUI();
            ((Button)sender).Enabled = false;
        }

        private void btAddSauce_Click(object sender, EventArgs e)
        {
            cur = new SpicySouce(cur);
            UpdateUI();
            ((Button)sender).Enabled = false;
        }
        private void ShowDishImage()
        {
            List<Image> layers = new List<Image>();

            cur.CollectImages(layers);

            if (layers.Count == 0) return;

            int width = layers[0].Width;
            int height = layers[0].Height;
            Bitmap final = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(final))
            {
                foreach (Image layer in layers)
                {
                    g.DrawImage(layer, 0, 0, width, height);
                }
            }

            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
            }
            pictureBox1.Image = final;
        }

    }
}
