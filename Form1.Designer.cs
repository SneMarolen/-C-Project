namespace mrlsne001_Project
{
    partial class Rondebosche
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rondebosche));
            this.lblName = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.grpboxOwner = new System.Windows.Forms.GroupBox();
            this.cbNo = new System.Windows.Forms.CheckBox();
            this.cbYes = new System.Windows.Forms.CheckBox();
            this.cmbCatalogue = new System.Windows.Forms.ComboBox();
            this.lblCatalogItems = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblCalculatedPrice = new System.Windows.Forms.Label();
            this.txtTicketsSold = new System.Windows.Forms.TextBox();
            this.lblTicketsSold = new System.Windows.Forms.Label();
            this.lsbSeating = new System.Windows.Forms.ListBox();
            this.lblSeating = new System.Windows.Forms.Label();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.totalOrdersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.totalCostVATInclToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.catalogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.countItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearCatalogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ticketsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calculatePriceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.btnCalcPay = new System.Windows.Forms.Button();
            this.grpboxPayment = new System.Windows.Forms.GroupBox();
            this.rdbCash = new System.Windows.Forms.RadioButton();
            this.rdbLayby = new System.Windows.Forms.RadioButton();
            this.rdbPrepaid = new System.Windows.Forms.RadioButton();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.printCatalogDocument = new System.Drawing.Printing.PrintDocument();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.grpboxOwner.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.grpboxPayment.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(15, 31);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(104, 16);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Customer &Name";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.Location = new System.Drawing.Point(15, 67);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(133, 16);
            this.lblTelephone.TabIndex = 2;
            this.lblTelephone.Text = "Customer Telep&hone";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(184, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(140, 22);
            this.txtName.TabIndex = 3;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(184, 61);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(140, 22);
            this.txtPhone.TabIndex = 4;
            // 
            // grpboxOwner
            // 
            this.grpboxOwner.Controls.Add(this.cbNo);
            this.grpboxOwner.Controls.Add(this.cbYes);
            this.grpboxOwner.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxOwner.Location = new System.Drawing.Point(18, 111);
            this.grpboxOwner.Name = "grpboxOwner";
            this.grpboxOwner.Size = new System.Drawing.Size(244, 100);
            this.grpboxOwner.TabIndex = 5;
            this.grpboxOwner.TabStop = false;
            this.grpboxOwner.Text = "Are you a spa&za shop owner?";
            this.grpboxOwner.Enter += new System.EventHandler(this.grpboxOwner_Enter);
            // 
            // cbNo
            // 
            this.cbNo.AutoSize = true;
            this.cbNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbNo.Location = new System.Drawing.Point(7, 59);
            this.cbNo.Name = "cbNo";
            this.cbNo.Size = new System.Drawing.Size(47, 20);
            this.cbNo.TabIndex = 1;
            this.cbNo.Text = "No";
            this.cbNo.UseVisualStyleBackColor = true;
            this.cbNo.CheckedChanged += new System.EventHandler(this.cbNo_CheckedChanged);
            // 
            // cbYes
            // 
            this.cbYes.AutoSize = true;
            this.cbYes.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbYes.Location = new System.Drawing.Point(7, 33);
            this.cbYes.Name = "cbYes";
            this.cbYes.Size = new System.Drawing.Size(53, 20);
            this.cbYes.TabIndex = 0;
            this.cbYes.Text = "Yes";
            this.cbYes.UseVisualStyleBackColor = true;
            this.cbYes.CheckedChanged += new System.EventHandler(this.cbYes_CheckedChanged);
            // 
            // cmbCatalogue
            // 
            this.cmbCatalogue.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCatalogue.FormattingEnabled = true;
            this.cmbCatalogue.Items.AddRange(new object[] {
            "Vegetable",
            "Can foods",
            "Carbohydrate foods",
            "Protein foods"});
            this.cmbCatalogue.Location = new System.Drawing.Point(15, 59);
            this.cmbCatalogue.Name = "cmbCatalogue";
            this.cmbCatalogue.Size = new System.Drawing.Size(184, 24);
            this.cmbCatalogue.TabIndex = 6;
            this.cmbCatalogue.Visible = false;
            // 
            // lblCatalogItems
            // 
            this.lblCatalogItems.AutoSize = true;
            this.lblCatalogItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCatalogItems.Location = new System.Drawing.Point(12, 34);
            this.lblCatalogItems.Name = "lblCatalogItems";
            this.lblCatalogItems.Size = new System.Drawing.Size(89, 16);
            this.lblCatalogItems.TabIndex = 7;
            this.lblCatalogItems.Text = "&Catalog Items";
            this.lblCatalogItems.Visible = false;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(281, 138);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(100, 22);
            this.txtPrice.TabIndex = 9;
            this.txtPrice.Visible = false;
            // 
            // lblCalculatedPrice
            // 
            this.lblCalculatedPrice.AutoSize = true;
            this.lblCalculatedPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalculatedPrice.Location = new System.Drawing.Point(6, 144);
            this.lblCalculatedPrice.Name = "lblCalculatedPrice";
            this.lblCalculatedPrice.Size = new System.Drawing.Size(185, 16);
            this.lblCalculatedPrice.TabIndex = 10;
            this.lblCalculatedPrice.Text = "Calculated &Price for each sale";
            this.lblCalculatedPrice.Visible = false;
            // 
            // txtTicketsSold
            // 
            this.txtTicketsSold.Location = new System.Drawing.Point(281, 170);
            this.txtTicketsSold.Name = "txtTicketsSold";
            this.txtTicketsSold.ReadOnly = true;
            this.txtTicketsSold.Size = new System.Drawing.Size(100, 22);
            this.txtTicketsSold.TabIndex = 11;
            this.txtTicketsSold.Visible = false;
            // 
            // lblTicketsSold
            // 
            this.lblTicketsSold.AutoSize = true;
            this.lblTicketsSold.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTicketsSold.Location = new System.Drawing.Point(6, 170);
            this.lblTicketsSold.Name = "lblTicketsSold";
            this.lblTicketsSold.Size = new System.Drawing.Size(222, 16);
            this.lblTicketsSold.TabIndex = 12;
            this.lblTicketsSold.Text = "&Accumulated Total number of tickets";
            this.lblTicketsSold.Visible = false;
            // 
            // lsbSeating
            // 
            this.lsbSeating.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsbSeating.FormattingEnabled = true;
            this.lsbSeating.ItemHeight = 16;
            this.lsbSeating.Location = new System.Drawing.Point(9, 47);
            this.lsbSeating.Name = "lsbSeating";
            this.lsbSeating.Size = new System.Drawing.Size(199, 84);
            this.lsbSeating.TabIndex = 13;
            this.lsbSeating.Visible = false;
            // 
            // lblSeating
            // 
            this.lblSeating.AutoSize = true;
            this.lblSeating.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeating.Location = new System.Drawing.Point(6, 28);
            this.lblSeating.Name = "lblSeating";
            this.lblSeating.Size = new System.Drawing.Size(140, 16);
            this.lblSeating.TabIndex = 14;
            this.lblSeating.Text = "&Seating Arrangements";
            this.lblSeating.Visible = false;
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.totalOrdersToolStripMenuItem,
            this.totalCostVATInclToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // totalOrdersToolStripMenuItem
            // 
            this.totalOrdersToolStripMenuItem.Name = "totalOrdersToolStripMenuItem";
            this.totalOrdersToolStripMenuItem.Size = new System.Drawing.Size(223, 26);
            this.totalOrdersToolStripMenuItem.Text = "Total &Orders";
            this.totalOrdersToolStripMenuItem.Click += new System.EventHandler(this.totalOrdersToolStripMenuItem_Click);
            // 
            // totalCostVATInclToolStripMenuItem
            // 
            this.totalCostVATInclToolStripMenuItem.Name = "totalCostVATInclToolStripMenuItem";
            this.totalCostVATInclToolStripMenuItem.Size = new System.Drawing.Size(223, 26);
            this.totalCostVATInclToolStripMenuItem.Text = "Total Cost (Ta&x incl.)";
            this.totalCostVATInclToolStripMenuItem.Click += new System.EventHandler(this.totalCostVATInclToolStripMenuItem_Click);
            // 
            // catalogToolStripMenuItem
            // 
            this.catalogToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewItemToolStripMenuItem,
            this.deleteItemToolStripMenuItem,
            this.countItemsToolStripMenuItem,
            this.clearCatalogToolStripMenuItem,
            this.printToolStripMenuItem});
            this.catalogToolStripMenuItem.Name = "catalogToolStripMenuItem";
            this.catalogToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.catalogToolStripMenuItem.Text = "Cata&log";
            // 
            // addNewItemToolStripMenuItem
            // 
            this.addNewItemToolStripMenuItem.Name = "addNewItemToolStripMenuItem";
            this.addNewItemToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.addNewItemToolStripMenuItem.Text = "A&dd new item";
            this.addNewItemToolStripMenuItem.Click += new System.EventHandler(this.addNewItemToolStripMenuItem_Click);
            // 
            // deleteItemToolStripMenuItem
            // 
            this.deleteItemToolStripMenuItem.Name = "deleteItemToolStripMenuItem";
            this.deleteItemToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.deleteItemToolStripMenuItem.Text = "&Delete item";
            this.deleteItemToolStripMenuItem.Click += new System.EventHandler(this.deleteItemToolStripMenuItem_Click);
            // 
            // countItemsToolStripMenuItem
            // 
            this.countItemsToolStripMenuItem.Name = "countItemsToolStripMenuItem";
            this.countItemsToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.countItemsToolStripMenuItem.Text = "Co&unt items";
            this.countItemsToolStripMenuItem.Click += new System.EventHandler(this.countItemsToolStripMenuItem_Click);
            // 
            // clearCatalogToolStripMenuItem
            // 
            this.clearCatalogToolStripMenuItem.Name = "clearCatalogToolStripMenuItem";
            this.clearCatalogToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.clearCatalogToolStripMenuItem.Text = "Clear Catalo&g";
            this.clearCatalogToolStripMenuItem.Click += new System.EventHandler(this.clearCatalogToolStripMenuItem_Click);
            // 
            // printToolStripMenuItem
            // 
            this.printToolStripMenuItem.Name = "printToolStripMenuItem";
            this.printToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.printToolStripMenuItem.Text = "P&rint";
            this.printToolStripMenuItem.Click += new System.EventHandler(this.printToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changeColorToolStripMenuItem,
            this.changeFontToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(49, 24);
            this.editToolStripMenuItem.Text = "E&dit";
            // 
            // changeColorToolStripMenuItem
            // 
            this.changeColorToolStripMenuItem.Name = "changeColorToolStripMenuItem";
            this.changeColorToolStripMenuItem.Size = new System.Drawing.Size(291, 26);
            this.changeColorToolStripMenuItem.Text = "C&hange Personal Details Color";
            this.changeColorToolStripMenuItem.Click += new System.EventHandler(this.changeColorToolStripMenuItem_Click);
            // 
            // changeFontToolStripMenuItem
            // 
            this.changeFontToolStripMenuItem.Name = "changeFontToolStripMenuItem";
            this.changeFontToolStripMenuItem.Size = new System.Drawing.Size(291, 26);
            this.changeFontToolStripMenuItem.Text = "Change Personal Details Fon&t";
            this.changeFontToolStripMenuItem.Click += new System.EventHandler(this.changeFontToolStripMenuItem_Click);
            // 
            // ticketsToolStripMenuItem
            // 
            this.ticketsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calculatePriceToolStripMenuItem});
            this.ticketsToolStripMenuItem.Name = "ticketsToolStripMenuItem";
            this.ticketsToolStripMenuItem.Size = new System.Drawing.Size(68, 24);
            this.ticketsToolStripMenuItem.Text = "T&ickets";
            // 
            // calculatePriceToolStripMenuItem
            // 
            this.calculatePriceToolStripMenuItem.Name = "calculatePriceToolStripMenuItem";
            this.calculatePriceToolStripMenuItem.Size = new System.Drawing.Size(189, 26);
            this.calculatePriceToolStripMenuItem.Text = "Calc&ulate Price";
            this.calculatePriceToolStripMenuItem.Click += new System.EventHandler(this.calculatePriceToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.catalogToolStripMenuItem,
            this.editToolStripMenuItem,
            this.ticketsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(837, 28);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.Visible = false;
            // 
            // btnCalcPay
            // 
            this.btnCalcPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcPay.Location = new System.Drawing.Point(225, 58);
            this.btnCalcPay.Name = "btnCalcPay";
            this.btnCalcPay.Size = new System.Drawing.Size(124, 24);
            this.btnCalcPay.TabIndex = 15;
            this.btnCalcPay.Text = "Calculate Pay";
            this.btnCalcPay.UseVisualStyleBackColor = true;
            this.btnCalcPay.Visible = false;
            this.btnCalcPay.Click += new System.EventHandler(this.btnCalcPay_Click);
            // 
            // grpboxPayment
            // 
            this.grpboxPayment.Controls.Add(this.rdbCash);
            this.grpboxPayment.Controls.Add(this.rdbLayby);
            this.grpboxPayment.Controls.Add(this.rdbPrepaid);
            this.grpboxPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxPayment.Location = new System.Drawing.Point(219, 88);
            this.grpboxPayment.Name = "grpboxPayment";
            this.grpboxPayment.Size = new System.Drawing.Size(143, 107);
            this.grpboxPayment.TabIndex = 16;
            this.grpboxPayment.TabStop = false;
            this.grpboxPayment.Text = "Payment Methods";
            this.grpboxPayment.Visible = false;
            // 
            // rdbCash
            // 
            this.rdbCash.AutoSize = true;
            this.rdbCash.Location = new System.Drawing.Point(7, 75);
            this.rdbCash.Name = "rdbCash";
            this.rdbCash.Size = new System.Drawing.Size(59, 20);
            this.rdbCash.TabIndex = 2;
            this.rdbCash.TabStop = true;
            this.rdbCash.Text = "Cash";
            this.rdbCash.UseVisualStyleBackColor = true;
            this.rdbCash.Visible = false;
            // 
            // rdbLayby
            // 
            this.rdbLayby.AutoSize = true;
            this.rdbLayby.Location = new System.Drawing.Point(7, 48);
            this.rdbLayby.Name = "rdbLayby";
            this.rdbLayby.Size = new System.Drawing.Size(65, 20);
            this.rdbLayby.TabIndex = 1;
            this.rdbLayby.TabStop = true;
            this.rdbLayby.Text = "Layby";
            this.rdbLayby.UseVisualStyleBackColor = true;
            this.rdbLayby.Visible = false;
            // 
            // rdbPrepaid
            // 
            this.rdbPrepaid.AutoSize = true;
            this.rdbPrepaid.Location = new System.Drawing.Point(7, 21);
            this.rdbPrepaid.Name = "rdbPrepaid";
            this.rdbPrepaid.Size = new System.Drawing.Size(76, 20);
            this.rdbPrepaid.TabIndex = 0;
            this.rdbPrepaid.TabStop = true;
            this.rdbPrepaid.Text = "Prepaid";
            this.rdbPrepaid.UseVisualStyleBackColor = true;
            this.rdbPrepaid.Visible = false;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(64, 99);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(55, 16);
            this.lblQuantity.TabIndex = 17;
            this.lblQuantity.Text = "&Quantity";
            this.lblQuantity.Visible = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(125, 96);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(74, 22);
            this.txtQuantity.TabIndex = 18;
            this.txtQuantity.Visible = false;
            // 
            // printCatalogDocument
            // 
            this.printCatalogDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printCatalogDocument_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.lblTelephone);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.txtPhone);
            this.groupBox1.Controls.Add(this.grpboxOwner);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(23, 34);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(365, 227);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Personal Details";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.pictureBox3);
            this.groupBox2.Controls.Add(this.cmbCatalogue);
            this.groupBox2.Controls.Add(this.lblQuantity);
            this.groupBox2.Controls.Add(this.grpboxPayment);
            this.groupBox2.Controls.Add(this.txtQuantity);
            this.groupBox2.Controls.Add(this.btnCalcPay);
            this.groupBox2.Controls.Add(this.lblCatalogItems);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(23, 278);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(368, 226);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Catalog";
            this.groupBox2.Visible = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::mrlsne001_Project.Properties.Resources.IMG_8781;
            this.pictureBox3.Location = new System.Drawing.Point(15, 127);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(184, 86);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 19;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblSeating);
            this.groupBox3.Controls.Add(this.lsbSeating);
            this.groupBox3.Controls.Add(this.lblCalculatedPrice);
            this.groupBox3.Controls.Add(this.txtTicketsSold);
            this.groupBox3.Controls.Add(this.lblTicketsSold);
            this.groupBox3.Controls.Add(this.txtPrice);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(406, 510);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(395, 199);
            this.groupBox3.TabIndex = 21;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Concert";
            this.groupBox3.Visible = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::mrlsne001_Project.Properties.Resources.IMG_8782;
            this.pictureBox2.Location = new System.Drawing.Point(406, 46);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(419, 442);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 23;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::mrlsne001_Project.Properties.Resources.IMG_8780;
            this.pictureBox1.Location = new System.Drawing.Point(23, 510);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(368, 233);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // btnClearAll
            // 
            this.btnClearAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.Location = new System.Drawing.Point(406, 719);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(124, 24);
            this.btnClearAll.TabIndex = 20;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Visible = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(548, 719);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(124, 24);
            this.btnExit.TabIndex = 24;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Visible = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Rondebosche
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(837, 766);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Rondebosche";
            this.Text = "Rondebosch Spaza Sale";
            this.Load += new System.EventHandler(this.Rondebosche_Load);
            this.grpboxOwner.ResumeLayout(false);
            this.grpboxOwner.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpboxPayment.ResumeLayout(false);
            this.grpboxPayment.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.GroupBox grpboxOwner;
        private System.Windows.Forms.CheckBox cbNo;
        private System.Windows.Forms.CheckBox cbYes;
        private System.Windows.Forms.ComboBox cmbCatalogue;
        private System.Windows.Forms.Label lblCatalogItems;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblCalculatedPrice;
        private System.Windows.Forms.TextBox txtTicketsSold;
        private System.Windows.Forms.Label lblTicketsSold;
        private System.Windows.Forms.ListBox lsbSeating;
        private System.Windows.Forms.Label lblSeating;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem totalOrdersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem totalCostVATInclToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem catalogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewItemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteItemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem countItemsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearCatalogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeFontToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ticketsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calculatePriceToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Button btnCalcPay;
        private System.Windows.Forms.GroupBox grpboxPayment;
        private System.Windows.Forms.RadioButton rdbCash;
        private System.Windows.Forms.RadioButton rdbLayby;
        private System.Windows.Forms.RadioButton rdbPrepaid;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Drawing.Printing.PrintDocument printCatalogDocument;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
    }
}

