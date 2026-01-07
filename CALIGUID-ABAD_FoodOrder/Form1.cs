using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CALIGUID_ABAD_FoodOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {   //variable declaration
            string Name = txtName.Text.ToString();
            if (Name == "") 
            {
                MessageBox.Show("Please enter your Name." , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //check if you chose payment method
            if (cboPayment.SelectedIndex == -1) 
            {
                MessageBox.Show("Please select Payment Method.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }

            //Choose whether Dine in or Takeout
            string DineInOrTakeOut;

            if (radDineIn.Checked == true)
            {
                DineInOrTakeOut = radDineIn.Text;
            }
            else
            {
                DineInOrTakeOut = radTakeOut.Text;
            }


            lstListOfItems.Items.Add("< Order Receipt >");
            lstListOfItems.Items.Add("Name: " + txtName.Text);
            lstListOfItems.Items.Add("Payment: " + cboPayment.SelectedItem);
            lstListOfItems.Items.Add("Dine-in or Take out: " + DineInOrTakeOut);


            // choose what food do you want to order
            string Menu = "";

            lstListOfItems.Items.Add("Menu: " + Menu);
            if (!chkGreekPizzanaol.Checked && !chkPizzanaolAlTaglio.Checked && !chkBagelPizzanaol.Checked && !chkVeggiePizzanaol.Checked)
            {
                MessageBox.Show("Please Select a food.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (chkGreekPizzanaol.Checked) 
            {
                lstListOfItems.Items.Add(chkGreekPizzanaol.Text);
                Menu += "\t" +  " Greek Pizzanaol ";
            }
            if (chkPizzanaolAlTaglio.Checked) 
            {
                lstListOfItems.Items.Add(chkPizzanaolAlTaglio.Text);
                Menu += "\t" +  " Pizzanaol Al Taglio ";
            }
            if (chkBagelPizzanaol.Checked ) 
            {
                lstListOfItems.Items.Add(chkBagelPizzanaol.Text);
                Menu += "\t" +  " Bagel Pizzanaol ";
            }
            if (chkVeggiePizzanaol.Checked) 
            {
                lstListOfItems.Items.Add(chkVeggiePizzanaol.Text);
                Menu += "\t" +  " Veggie Pizzanaol ";
            }
            
            

            //Choose what drinks do you want
            string Drinks = "";
            if (!chkSpritenaol.Checked && !chkCokenaol.Checked && !chkRoyalnaol.Checked)
            {
                MessageBox.Show("Please Select a drink.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lstListOfItems.Items.Add("Drinks: " + Drinks);
            if (chkSpritenaol.Checked)
            {
                lstListOfItems.Items.Add(chkSpritenaol.Text);
                Drinks += "\t" + " Spritenaol ";
            }
            if (chkCokenaol.Checked)
            {
                lstListOfItems.Items.Add(chkCokenaol.Text);
                Drinks += "\t" +  " Cokenaol ";
            }
            if (chkRoyalnaol.Checked)
            {
                lstListOfItems.Items.Add(chkRoyalnaol.Text);
                Drinks += "\t" +  " Royalnaol ";
            }
           
          
        }

        private void btnRemoveAnItem_Click(object sender, EventArgs e)
        {
            //To remove a specific item in the listbox
            lstListOfItems.Items.RemoveAt(lstListOfItems.SelectedIndex);
        }

        private void btnRemoveAllItem_Click(object sender, EventArgs e)
        {
            //To remove all the item in the listbox
            lstListOfItems.Items.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // To exit the application
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            //To clear all in the form
            txtName.Clear();
            cboPayment.Text = string.Empty;
            radDineIn.Checked = false;
            radTakeOut.Checked = false;
            chkGreekPizzanaol.Checked = false;
            chkPizzanaolAlTaglio.Checked = false;
            chkBagelPizzanaol.Checked = false;
            chkVeggiePizzanaol.Checked = false;
            chkSpritenaol.Checked = false;
            chkCokenaol.Checked = false;
            chkRoyalnaol.Checked = false;
        }
    }
}
