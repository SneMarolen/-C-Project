using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mrlsne001_Project
{
    public partial class Rondebosche: Form
    {
        //global declaration of Catalogue prices
        const decimal vegPrice = 5.00m;
        const decimal canfoodsPrice = 10.00m;
        const decimal proteinPrice = 15.00m;
        const decimal carboPrice = 10.00m;

        //global declaratipn of payment taxes
        const decimal prepaidTax = 0.02m;
        const decimal laybyTax = 0.03m;

        //global declaration of Total Cost and Total Orders
        int totalOrders;
        decimal totalCost;

        //global declaration of count catalog
        int countCatalogItems = 0;

        
        //array for seating arrangements and prices
        string[] seatingArrangements = { "Orchestra", "Mezzanine", "General", "Balcony" };
        decimal[] seatingPrices = { 500m, 300m, 150m, 50m };
        int ticketCount;
        decimal finalPrice;
        
        public Rondebosche()
        {
            InitializeComponent();
        }

        private void CalculatePayMethod()
        {
           decimal itemCost = 0;
           decimal totalPay = 0;
           int quantity;
           string items = cmbCatalogue.SelectedItem.ToString();
            try
            {
                quantity = int.Parse(txtQuantity.Text);
                if (quantity > 20)
                {
                    MessageBox.Show("You can only select a maximum of 20 units.", "Quantity Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                
                //selecting item from catalog
                switch (items)
                {
                    case "Vegetable":
                        itemCost = vegPrice;
                        break;
                    case "Can foods":
                        itemCost = canfoodsPrice;
                        break;
                    case "Protein foods":
                        itemCost = proteinPrice;
                        break;
                    case "Carbohydrate foods":
                        itemCost = carboPrice;
                        break;
                    default:
                        MessageBox.Show("Please select an item from the catalog", "Catalog Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        break;
                }
                
                //selecting payment method
                if (rdbCash.Checked | rdbLayby.Checked | rdbPrepaid.Checked)
                {
                    if (rdbCash.Checked)
                        totalPay = quantity * itemCost;
                    else
                    if (rdbPrepaid.Checked)
                        totalPay = quantity * (itemCost + (itemCost * prepaidTax));
                    else
                    if (rdbLayby.Checked)
                        totalPay = quantity * (itemCost + (itemCost * laybyTax));

                    MessageBox.Show("Your Calculated Pay is: " + totalPay.ToString("C"), "Calculated Pay", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    totalCost += totalPay;
                    totalOrders += 1;
                
                }
                else
                {
                    MessageBox.Show("Please select a payment method.", "Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid quantity found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void clearCatalogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult ReturnDialogResult;
            string MessageString;

            //Confirm clearing of list
            MessageString = "Would you like to clear Catalog List?";
            ReturnDialogResult = MessageBox.Show(MessageString, "Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (ReturnDialogResult == DialogResult.Yes)     
            {
                cmbCatalogue.Items.Clear();
                totalOrders = 0;
                totalCost = 0;
                txtQuantity.Clear();
            }

        }

        private void grpboxOwner_Enter(object sender, EventArgs e)
        {
            
        }

        private void cbYes_CheckedChanged(object sender, EventArgs e)
        {
            lblCatalogItems.Visible = true;
            lblQuantity.Visible = true;
            txtQuantity.Visible = true;
            menuStrip1.Visible = true;
            btnCalcPay.Visible = true;
            btnExit.Visible = true;
            btnClearAll.Visible = true;
            cmbCatalogue.Visible = true;
            rdbCash.Visible = true;
            rdbLayby.Visible = true;
            rdbPrepaid.Visible = true;
            grpboxPayment.Visible = true;
            lsbSeating.Visible = true;
            lblSeating.Visible = true;
            lblCalculatedPrice.Visible = true;
            txtPrice.Visible = true;
            lblTicketsSold.Visible = true;
            txtTicketsSold.Visible = true;
            groupBox3.Visible = true;
            groupBox2.Visible = true;
            pictureBox1.Visible = true;
            pictureBox3.Visible = true;
            cbNo.Checked = false;
                
        }

        private void btnCalcPay_Click(object sender, EventArgs e)
        {
            string name;
            int phone;
            try
            {
                name = txtName.Text;
                phone = int.Parse(txtPhone.Text);
                if (txtPhone.TextLength == 10) //ensures 10-digit phone number
                {
                    CalculatePayMethod(); //calling calculate method
                }
                else
                {
                    MessageBox.Show("Phone number can only be 10 digits.", "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid inputs found.\r\nPlease re-enter Name or Telephone", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbNo_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("This seasonal sale is for spaza shop owners only.\r\nWe thank you for your interest in our program but if you are not a \r\nspaza shop owner, we cannot provide you with any assistance.", "Notification");
            //if cbYes was accidentally checked before cbNo, then those conditions must be reverted
            lblCatalogItems.Visible = false;
            lblQuantity.Visible = false;
            txtQuantity.Visible = false;
            menuStrip1.Visible = false;
            btnCalcPay.Visible = false;
            btnClearAll.Visible = false;
            btnExit.Visible = false;
            cmbCatalogue.Visible = false;
            rdbCash.Visible = false;
            rdbLayby.Visible = false;
            rdbPrepaid.Visible = false;
            grpboxPayment.Visible = false;
            groupBox3.Visible = false;
            groupBox2.Visible = false;
            pictureBox1.Visible = false;
            pictureBox3.Visible = false;
            cbYes.Checked = false;
            cbNo.Checked = false;

            //after 'MessageBoxButton.Ok' is clicked, inputs are cleared for next user, and refocused on Name
            txtPhone.Clear();
            txtName.Clear();
            txtName.Focus();
                
        }

        private void changeFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            txtName.Font = fontDialog1.Font;
            txtPhone.Font = fontDialog1.Font;
        }

        private void changeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            txtName.ForeColor = colorDialog1.Color;
            txtPhone.ForeColor = colorDialog1.Color;
        }

        private void addNewItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool itemFound = false;
            int itemIndex = 0;

            if (!string.IsNullOrEmpty(cmbCatalogue.Text))
            {
                while (!itemFound && itemIndex < cmbCatalogue.Items.Count)
                {
                    if (cmbCatalogue.Text == cmbCatalogue.Items[itemIndex].ToString())
                    {
                        itemFound = true;
                    }
                    else
                    {
                        itemIndex++;
                    }
                }

                if (itemFound)
                {
                    MessageBox.Show("Duplicate Catalog Item.", "Add Failed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    // If it's not in the list, add it
                    cmbCatalogue.Items.Add(cmbCatalogue.Text);
                    cmbCatalogue.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Enter catalog item to add to the list", "No item found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            cmbCatalogue.Focus();
        }

        private void printCatalogDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Handles printing and print previews when printing all items in the catalog
            Font printFont = new Font("Arial", 12);
            float lineHeight = printFont.GetHeight() + 2;
            float horizontalPrintLocation = e.MarginBounds.Left;
            float verticalPrintLocation = e.MarginBounds.Top;
            string printLine;

            // Display the programmer's name
            printLine = "Programmed by: Sne Marolen";
            e.Graphics.DrawString(printLine, printFont, Brushes.Black, horizontalPrintLocation, verticalPrintLocation);
            verticalPrintLocation += lineHeight * 2;

            // Print heading
            using (Font headingFont = new Font("Arial", 14, FontStyle.Bold))
            {
                printLine = "Catalogue List";
                e.Graphics.DrawString(printLine, headingFont, Brushes.Black, horizontalPrintLocation, verticalPrintLocation);
                // Underline the heading
                printLine = "___________";
                e.Graphics.DrawString(printLine, headingFont, Brushes.Black, horizontalPrintLocation, verticalPrintLocation);
                verticalPrintLocation += lineHeight;
            }

            // Loop through the entire list and print each item in the list
            for (int i = 0; i < cmbCatalogue.Items.Count; i++)
            {
                // Set up a line
                printLine = cmbCatalogue.Items[i].ToString();
                // Send the line to the graphics page object
                e.Graphics.DrawString(printLine, printFont, Brushes.Black, horizontalPrintLocation, verticalPrintLocation);
                // Increment the Y position for the next line
                verticalPrintLocation += lineHeight;
            }
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //print the catalog list
            printPreviewDialog1.Document = printCatalogDocument;
            printPreviewDialog1.ShowDialog();
        }

        private void countItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            countCatalogItems = cmbCatalogue.Items.Count;
            string message = "Number of counted items: " + countCatalogItems;
            string title = "Counted Items";
            MessageBoxButtons buttons = MessageBoxButtons.OK;
            MessageBoxIcon icon = MessageBoxIcon.Information;
            MessageBox.Show(message, title, buttons, icon);
        }

        private void deleteItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cmbCatalogue.SelectedIndex != -1)
            {
                cmbCatalogue.Items.RemoveAt(cmbCatalogue.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Select an item to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            cmbCatalogue.Focus();
        }

        private void totalOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Total Orders made: " + totalOrders.ToString(), "Total Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void totalCostVATInclToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Total Cost (inclusive of tax): " + totalCost.ToString("C"), "Total Cost", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CalculatePriceMethod()
        {
            decimal ticketPrice = 0;
            int selectedSeats = lsbSeating.SelectedIndex;
            try
            {
                if (selectedSeats == -1)
                {
                    MessageBox.Show("Please select your seating arrangement.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                for (int i = 0; i < seatingArrangements.Length; i++)
                {
                    if (selectedSeats == i)
                    {
                        ticketPrice = seatingPrices[i];
                        finalPrice += ticketPrice;
                        txtPrice.Text = finalPrice.ToString("C");

                        ticketCount++;
                        txtTicketsSold.Text = ticketCount.ToString();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void calculatePriceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalculatePriceMethod();
        }

        private void Rondebosche_Load(object sender, EventArgs e)
        {
            //display seating arrangements
            for (int i = 0; i < seatingArrangements.Length; i++)
            {
                lsbSeating.Items.Add(seatingArrangements[i]);
            }
            txtName.Focus();

            //tool tips
            toolTip1.SetToolTip(lblSeating, "Please note that ticket prices are based on the seating arrangements.");
            toolTip2.SetToolTip(pictureBox2, "The Rondebosch community has decided to come together and hold a monthly mass funding sale \r\nfor spaza shops located in Cape Metropole.  The sale is done in the last week of each month. The sale \r\nprovides spaza shop owners with a discount rate that is said to be lower than discounted shops.");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            DialogResult ReturnDialogResult;
            string MessageString;

            //Confirm clearing of form
            MessageString = "Are you sure you would like to clear the form?";
            ReturnDialogResult = MessageBox.Show(MessageString, "Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (ReturnDialogResult == DialogResult.Yes)
            {
                cmbCatalogue.Items.Clear();
                lsbSeating.Items.Clear();
                totalOrders = 0;
                totalCost = 0;
                txtQuantity.Clear();
                txtName.Clear();
                txtPhone.Clear();
                txtPrice.Clear();
                txtTicketsSold.Clear();
                rdbCash.Checked = false;
                rdbLayby.Checked = false;
                rdbPrepaid.Checked = false;
                cbYes.Checked = false;
                txtName.Focus();
            }
        }
    }
}
