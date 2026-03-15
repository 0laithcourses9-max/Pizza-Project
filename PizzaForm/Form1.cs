using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PizzaForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void updateSize()
        {
            if(rbSmall.Checked)
                lblSizeOrdered.Text = "Small";

            if (rbMedium.Checked)
                lblSizeOrdered.Text = "Medium";

            if (rbLarge.Checked)
                lblSizeOrdered.Text = "Large";

            updateTotalPrice();
        }

        private void updateCrustType()
        {
            if(rbThinCrust.Checked)
                lblCrustTypeOrdered.Text = "Thin Crust";

            if(rbThickCrust.Checked)
                lblCrustTypeOrdered.Text = "Thick Crust";

            updateTotalPrice();
        }

        private void updateToppings()
        {
            string toppings = "";

            if (chkExtraCheese.Checked)
                toppings += "Extra Cheese, ";

            if (chkMushrooms.Checked)
                toppings += "Mushrooms, ";

            if (chkTomatoes.Checked)
                toppings += "Tomatoes, ";

            if (chkOnion.Checked)
                toppings += "Onion, ";

            if (chkOlives.Checked)
                toppings += "Olives, ";

            if (chkGreenPappers.Checked)
                toppings += "Green Peppers, ";

            if (toppings == "")
                toppings = "No Toppings";
            else
                toppings = toppings.Remove(toppings.Length - 2);

            lblToppingsOrdered.Text = toppings;
            updateTotalPrice();

        }

        private void updateWhereToEat()
        {
            if(rbEatIn.Checked)
                lblWhereToEatOrdered.Text = "Eat In";

            if (rbTakeOut.Checked)
                lblWhereToEatOrdered.Text = "Take Out";
        }



        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gbSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
        }


        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            updateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            updateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            updateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            updateCrustType();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            updateCrustType();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            updateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            updateWhereToEat();
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private void chkGreenPappers_CheckedChanged(object sender, EventArgs e)
        {
            updateToppings();
        }

        private int calculateToppings()
        {
            int toppings = 0;

            if (chkExtraCheese.Checked)
                toppings += Convert.ToInt32(chkExtraCheese.Tag);
            if (chkMushrooms.Checked)
                toppings += Convert.ToInt32(chkMushrooms.Tag);
            if (chkTomatoes.Checked)
                toppings += Convert.ToInt32(chkTomatoes.Tag);
            if (chkOnion.Checked)
                toppings += Convert.ToInt32(chkOnion.Tag);
            if (chkOlives.Checked)
                toppings += Convert.ToInt32(chkOlives.Tag);
            if (chkGreenPappers.Checked)
                toppings += Convert.ToInt32(chkGreenPappers.Tag);

            return toppings;
        }

        private int calculateSize()
        {
            int size = 0;

            if (rbSmall.Checked)
                return Convert.ToInt32(rbSmall.Tag);

            if (rbMedium.Checked)
                return Convert.ToInt32(rbMedium.Tag);

            if (rbLarge.Checked)
                return Convert.ToInt32(rbLarge.Tag);

            return size;
        }

        private int calculateCrustType()
        {
            int crustType = 0;

            if (rbThinCrust.Checked)
                return Convert.ToInt32(rbThinCrust.Tag);

            if (rbThickCrust.Checked)
                return Convert.ToInt32(rbThickCrust.Tag);

            return crustType;
        }

        private void updateTotalPrice()
        {
            int totalPrice = 0;

            totalPrice += calculateCrustType();
            totalPrice += calculateToppings();
            totalPrice += calculateSize();

            lblTotalPriceOrdered.Text = "$" + totalPrice.ToString();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbToppings.Enabled = true;  
            gbWhereToEat.Enabled = true;

            rbMedium.Checked = true;

            chkExtraCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkOnion.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPappers.Checked = false;

            rbThickCrust.Checked = true;

            rbEatIn.Checked = true;

            btnOrderPizza.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnResetForm_Click(sender, e);
            //updateSize();
            //updateCrustType();
            //updateToppings();
            //updateWhereToEat();
            //updateTotalPrice();
        }
    }
}
