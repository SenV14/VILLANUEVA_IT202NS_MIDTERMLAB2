using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VILLANUEVA_IT202NS_MIDTERMLAB2
{
    public partial class Example2 : Form
    {
        private double amount_paid, price, cash_given, change;
        private int quantity;

        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                variables.amount_paid = Convert.ToDouble(amt_paidtxtbox.Text);
                variables.cash_given = Convert.ToDouble(cash_giventxtbox.Text);
                variables.change = variables.cash_given - variables.amount_paid;
                changetxtbox.Text = variables.change.ToString("C");
                amt_paidtxtbox.Text = variables.amount_paid.ToString("C");
                cash_giventxtbox.Text = variables.cash_given.ToString("C");
            }
            catch (Exception)
            {
                MessageBox.Show("Please verify amount provided.");
                quantitytxtbox();
            }
        }

        private void qtytxtbox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                variables.price = Convert.ToDouble(pricetxtbox.Text);
                variables.quantity = Convert.ToInt32(qtytxtbox.Text);
                variables.amount_paid = variables.price * variables.quantity;
                amt_paidtxtbox.Text = variables.amount_paid.ToString("n");
                cash_giventxtbox.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show("Please indicate the quantity for item chosen.");
                quantitytxtbox();
            }
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                    c.Text = "";
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Combo Meal A", "89.50");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Friend Meal A", "391.90");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Double Value Meal A", "191.00");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Family Combo Meal A", "799.30");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Family Combo Meal A", "799.30");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Combo Meal B", "120.50");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Combo Meal B", "120.50");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Breakfast Meal A", "91.30");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Breakfast Meal A", "91.30");
            GetPriceItemValue();
            quantitytxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Breakfast Meal A", "91.30");
            GetPriceItemValue();
            quantitytxtbox();
        }

        public Example2()
        {
            InitializeComponent();
        }
        private void GetPriceItemValue()
        {
            itemnametxtbox.Text = (price_item_value.GetItemName());
            pricetxtbox.Text = (price_item_value.GetPrice());
        }

        private void quantitytxtbox()
        {
            qtytxtbox.Clear();
            qtytxtbox.Focus();
        }
    }
}
