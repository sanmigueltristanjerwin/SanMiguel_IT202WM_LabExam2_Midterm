using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace SanMiguel_IT202WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        double totalAmount = 0;
        string receiptHeader = "\t   ------WELCOME TO 4JEE FOOD INCORPORATED------\n\n";
        public Form1()
        {
            InitializeComponent();
        }
        private void AddItem(string itemName, double price)
        {
            if (typeofordercombo.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Type of Order first!", "Notice");
                return;
            }
            // Added Reference to ask for Quantity before adding item to receipt
            string input = Microsoft.VisualBasic.Interaction.InputBox($"How many {itemName}? (₱{price} each) ", "Quantity", "1");

            if (int.TryParse(input, out int quantity) && quantity > 0)
            {
                if (txtReceipt.Text == receiptHeader)
                {
                    txtReceipt.AppendText($"\t\tORDER TYPE: {typeofordercombo.Text}\r\n");
                    txtReceipt.AppendText("------------------------------------------------------------------\r\n\n");
                }
                double subtotal = price * quantity;
                totalAmount += subtotal;

                string itemLine = $"{itemName} x{quantity}".PadRight(50);
                string priceLine = "₱" + subtotal.ToString("N2");


                txtReceipt.AppendText($"{itemLine}{priceLine}\r\n");

                totaltxt.Text = totalAmount.ToString("N2");
                amountpaidtxt.Enabled = true;
            }
        }
        private void AddDrink(string drinkName, double smallPrice, double mediumPrice, double largePrice)
        {
            if (typeofordercombo.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Type of Order first!", "Notice");
                return;

            }
            string sizeInput = Microsoft.VisualBasic.Interaction.InputBox(
                "Choose Size:\n1 - Small\n2 - Medium\n3 - Large", "Select Size", "1");

            double selectedPrice = 0;
            string sizeLabel = "";

            switch (sizeInput)
            {
                case "1":
                    selectedPrice = smallPrice;
                    sizeLabel = "(S)";
                    break;
                case "2":
                    selectedPrice = mediumPrice;
                    sizeLabel = "(M)";
                    break;
                case "3":
                    selectedPrice = largePrice;
                    sizeLabel = "(L)";
                    break;
                default:
                    MessageBox.Show("Invalid Selection");
                    return;
            }
            string qtyInput = Microsoft.VisualBasic.Interaction.InputBox($"How many {sizeLabel} {drinkName}? (₱{selectedPrice} each)", "Quantity", "1");

            if (int.TryParse(qtyInput, out int quantity) && quantity > 0)
            {
                if (txtReceipt.Text == receiptHeader)
                {
                    txtReceipt.AppendText($"\t\tORDER TYPE: {typeofordercombo.Text}\r\n");
                    txtReceipt.AppendText("------------------------------------------------------------------\r\n\n");
                }
                double subtotal = selectedPrice * quantity;
                totalAmount += subtotal;

                string itemLine = $"{drinkName}{sizeLabel} x{quantity}".PadRight(50);
                string priceLine = "₱" + subtotal.ToString("N2");


                txtReceipt.AppendText($"{itemLine}{priceLine}");
                totaltxt.Text = totalAmount.ToString("N2");
                amountpaidtxt.Enabled = true;
            }
        }

        private void btnCoke_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (totalAmount <= 0)
            {
                MessageBox.Show("No items ordered to print!", "Notice");
                return;
            }

            if (double.TryParse(amountpaidtxt.Text, out double paid))
            {
                if (paid < totalAmount)
                {
                    MessageBox.Show("Insufficient Payment!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double change = paid - totalAmount;
                changetxt.Text = change.ToString("N2");

                string finalReceipt = txtReceipt.Text +
                      "\n------------------------------------------------------------------" +
                     $"\nTOTAL: \t\t ₱{totalAmount:N2}" +
                     $"\nPAID: \t\t ₱{paid:N2}" +
                     $"\nCHANGE: \t ₱{change:N2}" +
                      "\n\n THANK YOU FOR EATING WITH US!";

                MessageBox.Show(finalReceipt, "Receipt");

                resetbutton_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Please enter a valid payment amount!", "Error");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtReceipt.Text = receiptHeader;
            amountpaidtxt.Enabled = false;
        }

        private void sinigang_Click(object sender, EventArgs e)
        {
            AddItem("Sinigang", 500.00);
        }

        private void adobo_Click(object sender, EventArgs e)
        {
            AddItem("Adobo", 450.00);
        }

        private void tinola_Click(object sender, EventArgs e)
        {
            AddItem("Tinola", 550.00);
        }

        private void bulalo_Click(object sender, EventArgs e)
        {
            AddItem("Bulalo", 600.00);
        }

        private void pepsi_Click(object sender, EventArgs e)
        {
            AddDrink("Pepsi", 20.00, 30.00, 40.00);
        }

        private void icetea_Click(object sender, EventArgs e)
        {
            AddDrink("Ice Tea", 20.00, 30.00, 40.00);
        }

        private void resetbutton_Click(object sender, EventArgs e)
        {
            totalAmount = 0;
            txtReceipt.Text = receiptHeader;
            totaltxt.Text = "0.00";
            amountpaidtxt.Clear();
            changetxt.Text = "0.00";
            typeofordercombo.SelectedIndex = -1;
            amountpaidtxt.Enabled = false;
        }
    }
}
