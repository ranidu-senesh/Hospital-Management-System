namespace Anthima
{
    partial class Dashbord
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
            components = new System.ComponentModel.Container();
            AddPbtn = new Button();
            Plistbtn = new Button();
            Docbtn = new Button();
            Invenbtn = new Button();
            Billingbtn = new Button();
            imageList1 = new ImageList(components);
            label1 = new Label();
            Homebtn = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label8 = new Label();
            Desitbl = new TextBox();
            label7 = new Label();
            Addbtn = new Button();
            comboBox1 = new ComboBox();
            AddresTB = new TextBox();
            DOBTB = new TextBox();
            ContactTB = new TextBox();
            NameTB = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            label9 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel3 = new Panel();
            entgrid = new DataGridView();
            surgengrid = new DataGridView();
            cardiogrid = new DataGridView();
            physyGrid = new DataGridView();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label10 = new Label();
            panel4 = new Panel();
            DspesioBOx = new ComboBox();
            label11 = new Label();
            DocADDbtn = new Button();
            DocID = new TextBox();
            label12 = new Label();
            label13 = new Label();
            DocName = new TextBox();
            panel5 = new Panel();
            AddPhamacybtn = new Button();
            AddConsumebtn = new Button();
            panel6 = new Panel();
            inventoryView2 = new DataGridView();
            InventBox2 = new ComboBox();
            inventadd = new Button();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            inventcount = new TextBox();
            panel7 = new Panel();
            Medicineview = new DataGridView();
            label25 = new Label();
            label24 = new Label();
            label23 = new Label();
            Mediprice = new TextBox();
            supname = new TextBox();
            tabletname = new TextBox();
            mediADDbtn = new Button();
            panel8 = new Panel();
            pictureBox2 = new PictureBox();
            label26 = new Label();
            Qantitybox = new ComboBox();
            label22 = new Label();
            panel9 = new Panel();
            numericUpDown1 = new NumericUpDown();
            label27 = new Label();
            billptntxt = new TextBox();
            billProcessbtn = new Button();
            label30 = new Label();
            label29 = new Label();
            label28 = new Label();
            billinfotxt = new TextBox();
            panel10 = new Panel();
            panel11 = new Panel();
            label36 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label35 = new Label();
            outPrice = new TextBox();
            outcondition = new TextBox();
            outname = new TextBox();
            label34 = new Label();
            label33 = new Label();
            label32 = new Label();
            label31 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)entgrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)surgengrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardiogrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)physyGrid).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)inventoryView2).BeginInit();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Medicineview).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            panel10.SuspendLayout();
            panel11.SuspendLayout();
            SuspendLayout();
            // 
            // AddPbtn
            // 
            AddPbtn.BackColor = SystemColors.ActiveCaption;
            AddPbtn.Location = new Point(12, 108);
            AddPbtn.Name = "AddPbtn";
            AddPbtn.Size = new Size(113, 43);
            AddPbtn.TabIndex = 1;
            AddPbtn.Text = "Add Patient\r\n";
            AddPbtn.UseVisualStyleBackColor = false;
            AddPbtn.Click += AddPbtn_Click;
            // 
            // Plistbtn
            // 
            Plistbtn.BackColor = SystemColors.ActiveCaption;
            Plistbtn.Location = new Point(12, 166);
            Plistbtn.Name = "Plistbtn";
            Plistbtn.Size = new Size(113, 43);
            Plistbtn.TabIndex = 2;
            Plistbtn.Text = "Patient list\r\n";
            Plistbtn.UseVisualStyleBackColor = false;
            Plistbtn.Click += Plistbtn_Click;
            // 
            // Docbtn
            // 
            Docbtn.BackColor = SystemColors.ActiveCaption;
            Docbtn.Location = new Point(12, 224);
            Docbtn.Name = "Docbtn";
            Docbtn.Size = new Size(113, 43);
            Docbtn.TabIndex = 3;
            Docbtn.Text = "Doctors\r\n";
            Docbtn.UseVisualStyleBackColor = false;
            Docbtn.Click += Docbtn_Click;
            // 
            // Invenbtn
            // 
            Invenbtn.BackColor = SystemColors.ActiveCaption;
            Invenbtn.Location = new Point(12, 282);
            Invenbtn.Name = "Invenbtn";
            Invenbtn.Size = new Size(113, 43);
            Invenbtn.TabIndex = 4;
            Invenbtn.Text = "Inventory";
            Invenbtn.UseVisualStyleBackColor = false;
            Invenbtn.Click += Invenbtn_Click;
            // 
            // Billingbtn
            // 
            Billingbtn.BackColor = SystemColors.ActiveCaption;
            Billingbtn.Location = new Point(12, 345);
            Billingbtn.Name = "Billingbtn";
            Billingbtn.Size = new Size(113, 43);
            Billingbtn.TabIndex = 5;
            Billingbtn.Text = "Billing\r\n";
            Billingbtn.UseVisualStyleBackColor = false;
            Billingbtn.Click += Billingbtn_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(353, 178);
            label1.Name = "label1";
            label1.Size = new Size(218, 28);
            label1.TabIndex = 7;
            label1.Text = "Wellcome to HMS";
            // 
            // Homebtn
            // 
            Homebtn.BackColor = SystemColors.ActiveCaption;
            Homebtn.Location = new Point(12, 36);
            Homebtn.Name = "Homebtn";
            Homebtn.Size = new Size(113, 43);
            Homebtn.TabIndex = 8;
            Homebtn.Text = "Home\r\n\r\n";
            Homebtn.TextAlign = ContentAlignment.BottomCenter;
            Homebtn.UseVisualStyleBackColor = false;
            Homebtn.Click += Homebtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.hos;
            pictureBox1.Location = new Point(157, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(631, 414);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(Desitbl);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(Addbtn);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(AddresTB);
            panel1.Controls.Add(DOBTB);
            panel1.Controls.Add(ContactTB);
            panel1.Controls.Add(NameTB);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(157, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(631, 441);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(23, 332);
            label8.Name = "label8";
            label8.Size = new Size(107, 20);
            label8.TabIndex = 14;
            label8.Text = "Major diseases";
            // 
            // Desitbl
            // 
            Desitbl.Location = new Point(160, 329);
            Desitbl.Name = "Desitbl";
            Desitbl.Size = new Size(288, 27);
            Desitbl.TabIndex = 13;
            Desitbl.TextChanged += Desitbl_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(196, 23);
            label7.Name = "label7";
            label7.Size = new Size(222, 24);
            label7.TabIndex = 12;
            label7.Text = "Register new patient\r\n";
            // 
            // Addbtn
            // 
            Addbtn.Location = new Point(354, 385);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(94, 29);
            Addbtn.TabIndex = 11;
            Addbtn.Text = "Add";
            Addbtn.UseVisualStyleBackColor = true;
            Addbtn.Click += Addbtn_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Male", "Female" });
            comboBox1.Location = new Point(160, 183);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(175, 28);
            comboBox1.TabIndex = 10;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // AddresTB
            // 
            AddresTB.Location = new Point(160, 281);
            AddresTB.Name = "AddresTB";
            AddresTB.Size = new Size(288, 27);
            AddresTB.TabIndex = 9;
            AddresTB.TextChanged += AddresTB_TextChanged;
            // 
            // DOBTB
            // 
            DOBTB.Location = new Point(160, 233);
            DOBTB.Name = "DOBTB";
            DOBTB.Size = new Size(288, 27);
            DOBTB.TabIndex = 8;
            DOBTB.TextChanged += DOBTB_TextChanged;
            // 
            // ContactTB
            // 
            ContactTB.Location = new Point(160, 128);
            ContactTB.Name = "ContactTB";
            ContactTB.Size = new Size(288, 27);
            ContactTB.TabIndex = 6;
            ContactTB.TextChanged += ContactTB_TextChanged;
            // 
            // NameTB
            // 
            NameTB.Location = new Point(160, 81);
            NameTB.Name = "NameTB";
            NameTB.Size = new Size(288, 27);
            NameTB.TabIndex = 5;
            NameTB.TextChanged += NameTB_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(55, 281);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 4;
            label6.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 233);
            label5.Name = "label5";
            label5.Size = new Size(94, 20);
            label5.TabIndex = 3;
            label5.Text = "Date of birth";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 186);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 2;
            label4.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 131);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 1;
            label3.Text = "Contact";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 84);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 0;
            label2.Text = "Name";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(label9);
            panel2.Location = new Point(157, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(631, 441);
            panel2.TabIndex = 15;
            panel2.Paint += panel2_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 31);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(588, 387);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(269, 31);
            label9.Name = "label9";
            label9.Size = new Size(76, 20);
            label9.TabIndex = 1;
            label9.Text = "Testlabale";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveCaption;
            panel3.Controls.Add(entgrid);
            panel3.Controls.Add(surgengrid);
            panel3.Controls.Add(cardiogrid);
            panel3.Controls.Add(physyGrid);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label14);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(157, 24);
            panel3.Name = "panel3";
            panel3.Size = new Size(689, 967);
            panel3.TabIndex = 3;
            panel3.Paint += panel3_Paint;
            // 
            // entgrid
            // 
            entgrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            entgrid.Location = new Point(399, 756);
            entgrid.Name = "entgrid";
            entgrid.RowHeadersWidth = 51;
            entgrid.Size = new Size(269, 188);
            entgrid.TabIndex = 14;
            entgrid.CellContentClick += entgrid_CellContentClick;
            // 
            // surgengrid
            // 
            surgengrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            surgengrid.Location = new Point(35, 756);
            surgengrid.Name = "surgengrid";
            surgengrid.RowHeadersWidth = 51;
            surgengrid.Size = new Size(269, 188);
            surgengrid.TabIndex = 13;
            surgengrid.CellContentClick += surgengrid_CellContentClick;
            // 
            // cardiogrid
            // 
            cardiogrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            cardiogrid.Location = new Point(380, 463);
            cardiogrid.Name = "cardiogrid";
            cardiogrid.RowHeadersWidth = 51;
            cardiogrid.Size = new Size(269, 188);
            cardiogrid.TabIndex = 12;
            cardiogrid.CellContentClick += cardiogrid_CellContentClick;
            // 
            // physyGrid
            // 
            physyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            physyGrid.Location = new Point(35, 463);
            physyGrid.Name = "physyGrid";
            physyGrid.RowHeadersWidth = 51;
            physyGrid.Size = new Size(269, 188);
            physyGrid.TabIndex = 11;
            physyGrid.CellContentClick += physyGrid_CellContentClick;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(23, 718);
            label18.Name = "label18";
            label18.Size = new Size(73, 20);
            label18.TabIndex = 10;
            label18.Text = "Surgeons";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(369, 718);
            label17.Name = "label17";
            label17.Size = new Size(92, 20);
            label17.TabIndex = 9;
            label17.Text = "ENT doctors";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(369, 421);
            label16.Name = "label16";
            label16.Size = new Size(91, 20);
            label16.TabIndex = 8;
            label16.Text = "Cardiologist";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(23, 421);
            label15.Name = "label15";
            label15.Size = new Size(120, 40);
            label15.TabIndex = 7;
            label15.Text = "Physiotherapists\r\n\r\n";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(23, 359);
            label14.Name = "label14";
            label14.Size = new Size(174, 23);
            label14.TabIndex = 6;
            label14.Text = "Categorized Doctors";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.FlatStyle = FlatStyle.Popup;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(227, 19);
            label10.Name = "label10";
            label10.Padding = new Padding(5, 0, 0, 0);
            label10.Size = new Size(155, 27);
            label10.TabIndex = 0;
            label10.Text = "Add new doctor";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ButtonHighlight;
            panel4.Controls.Add(DspesioBOx);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(DocADDbtn);
            panel4.Controls.Add(DocID);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label13);
            panel4.Controls.Add(DocName);
            panel4.Location = new Point(42, 49);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(0, 0, 0, 6);
            panel4.Size = new Size(542, 252);
            panel4.TabIndex = 5;
            // 
            // DspesioBOx
            // 
            DspesioBOx.FormattingEnabled = true;
            DspesioBOx.Items.AddRange(new object[] { "Cardiologist", "Physiotherapist", "Surgeon", "ENT", "Radiologist" });
            DspesioBOx.Location = new Point(185, 136);
            DspesioBOx.Name = "DspesioBOx";
            DspesioBOx.Size = new Size(151, 28);
            DspesioBOx.TabIndex = 6;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(39, 46);
            label11.Name = "label11";
            label11.Size = new Size(99, 20);
            label11.TabIndex = 6;
            label11.Text = "Doctor Name";
            // 
            // DocADDbtn
            // 
            DocADDbtn.Location = new Point(338, 197);
            DocADDbtn.Name = "DocADDbtn";
            DocADDbtn.Size = new Size(94, 29);
            DocADDbtn.TabIndex = 2;
            DocADDbtn.Text = "Add";
            DocADDbtn.UseVisualStyleBackColor = true;
            DocADDbtn.Click += DocADDbtn_Click;
            // 
            // DocID
            // 
            DocID.Location = new Point(185, 86);
            DocID.Name = "DocID";
            DocID.Size = new Size(247, 27);
            DocID.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(39, 93);
            label12.Name = "label12";
            label12.Size = new Size(55, 20);
            label12.TabIndex = 7;
            label12.Text = "Doc ID";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(39, 142);
            label13.Name = "label13";
            label13.Size = new Size(102, 20);
            label13.TabIndex = 8;
            label13.Text = "Specialization";
            // 
            // DocName
            // 
            DocName.Location = new Point(185, 43);
            DocName.Name = "DocName";
            DocName.Size = new Size(247, 27);
            DocName.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ActiveCaption;
            panel5.BackgroundImage = Properties.Resources.ChatGPT_Image_Apr_28__2025__07_14_30_AM;
            panel5.BackgroundImageLayout = ImageLayout.Stretch;
            panel5.Controls.Add(AddPhamacybtn);
            panel5.Controls.Add(AddConsumebtn);
            panel5.Location = new Point(157, 24);
            panel5.Name = "panel5";
            panel5.Size = new Size(689, 418);
            panel5.TabIndex = 9;
            panel5.Paint += panel5_Paint;
            // 
            // AddPhamacybtn
            // 
            AddPhamacybtn.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddPhamacybtn.Location = new Point(399, 186);
            AddPhamacybtn.Name = "AddPhamacybtn";
            AddPhamacybtn.Size = new Size(194, 97);
            AddPhamacybtn.TabIndex = 1;
            AddPhamacybtn.Text = "Phamacy\r\n management";
            AddPhamacybtn.UseVisualStyleBackColor = true;
            AddPhamacybtn.Click += AddPhamacybtn_Click;
            // 
            // AddConsumebtn
            // 
            AddConsumebtn.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddConsumebtn.Location = new Point(81, 185);
            AddConsumebtn.Name = "AddConsumebtn";
            AddConsumebtn.Size = new Size(189, 97);
            AddConsumebtn.TabIndex = 0;
            AddConsumebtn.Text = "View Consumables Management";
            AddConsumebtn.UseVisualStyleBackColor = true;
            AddConsumebtn.Click += AddConsumebtn_Click;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.ActiveCaption;
            panel6.Controls.Add(inventoryView2);
            panel6.Controls.Add(InventBox2);
            panel6.Controls.Add(inventadd);
            panel6.Controls.Add(label21);
            panel6.Controls.Add(label20);
            panel6.Controls.Add(label19);
            panel6.Controls.Add(inventcount);
            panel6.Location = new Point(157, 24);
            panel6.Name = "panel6";
            panel6.Size = new Size(689, 590);
            panel6.TabIndex = 2;
            panel6.Paint += panel6_Paint;
            // 
            // inventoryView2
            // 
            inventoryView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            inventoryView2.Location = new Point(11, 154);
            inventoryView2.Name = "inventoryView2";
            inventoryView2.RowHeadersWidth = 51;
            inventoryView2.Size = new Size(300, 338);
            inventoryView2.TabIndex = 17;
            inventoryView2.CellContentClick += inventoryView2_CellContentClick;
            // 
            // InventBox2
            // 
            InventBox2.FormattingEnabled = true;
            InventBox2.Items.AddRange(new object[] { "Disposable bedpans", "urinals", "gloves", "Hand sanitizers", "disinfectant wipes", "face masks", "" });
            InventBox2.Location = new Point(160, 91);
            InventBox2.Name = "InventBox2";
            InventBox2.Size = new Size(151, 28);
            InventBox2.TabIndex = 16;
            // 
            // inventadd
            // 
            inventadd.BackColor = SystemColors.MenuHighlight;
            inventadd.Location = new Point(574, 92);
            inventadd.Name = "inventadd";
            inventadd.Size = new Size(94, 29);
            inventadd.TabIndex = 5;
            inventadd.Text = "Add";
            inventadd.UseVisualStyleBackColor = false;
            inventadd.Click += inventadd_Click;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(433, 62);
            label21.Name = "label21";
            label21.Size = new Size(48, 20);
            label21.TabIndex = 4;
            label21.Text = "Count";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(156, 62);
            label20.Name = "label20";
            label20.Size = new Size(74, 20);
            label20.TabIndex = 3;
            label20.Text = "Item Type";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(290, 24);
            label19.Name = "label19";
            label19.Size = new Size(88, 23);
            label19.TabIndex = 2;
            label19.Text = "Add Items";
            // 
            // inventcount
            // 
            inventcount.Location = new Point(399, 92);
            inventcount.Name = "inventcount";
            inventcount.Size = new Size(125, 27);
            inventcount.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ActiveCaption;
            panel7.Controls.Add(Medicineview);
            panel7.Controls.Add(label25);
            panel7.Controls.Add(label24);
            panel7.Controls.Add(label23);
            panel7.Controls.Add(Mediprice);
            panel7.Controls.Add(supname);
            panel7.Controls.Add(tabletname);
            panel7.Controls.Add(mediADDbtn);
            panel7.Controls.Add(panel8);
            panel7.Location = new Point(157, 24);
            panel7.Name = "panel7";
            panel7.Size = new Size(689, 715);
            panel7.TabIndex = 18;
            panel7.Paint += panel7_Paint;
            // 
            // Medicineview
            // 
            Medicineview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Medicineview.Location = new Point(30, 398);
            Medicineview.Name = "Medicineview";
            Medicineview.RowHeadersWidth = 51;
            Medicineview.Size = new Size(620, 288);
            Medicineview.TabIndex = 12;
            Medicineview.CellContentClick += Medicineview_CellContentClick;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(42, 166);
            label25.Name = "label25";
            label25.Size = new Size(64, 20);
            label25.TabIndex = 10;
            label25.Text = "price Rs.";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(42, 107);
            label24.Name = "label24";
            label24.Size = new Size(62, 20);
            label24.TabIndex = 9;
            label24.Text = "supplier";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(42, 61);
            label23.Name = "label23";
            label23.Size = new Size(90, 20);
            label23.TabIndex = 8;
            label23.Text = "Tablet name";
            // 
            // Mediprice
            // 
            Mediprice.Location = new Point(134, 158);
            Mediprice.Name = "Mediprice";
            Mediprice.Size = new Size(125, 27);
            Mediprice.TabIndex = 5;
            Mediprice.TextChanged += Mediprice_TextChanged;
            // 
            // supname
            // 
            supname.Location = new Point(134, 102);
            supname.Name = "supname";
            supname.Size = new Size(125, 27);
            supname.TabIndex = 4;
            // 
            // tabletname
            // 
            tabletname.Location = new Point(134, 58);
            tabletname.Name = "tabletname";
            tabletname.Size = new Size(125, 27);
            tabletname.TabIndex = 3;
            // 
            // mediADDbtn
            // 
            mediADDbtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mediADDbtn.Location = new Point(354, 102);
            mediADDbtn.Name = "mediADDbtn";
            mediADDbtn.Size = new Size(94, 55);
            mediADDbtn.TabIndex = 0;
            mediADDbtn.Text = "Add";
            mediADDbtn.UseVisualStyleBackColor = true;
            mediADDbtn.Click += mediADDbtn_Click;
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.GradientActiveCaption;
            panel8.Controls.Add(pictureBox2);
            panel8.Controls.Add(label26);
            panel8.Controls.Add(Qantitybox);
            panel8.Controls.Add(label22);
            panel8.Location = new Point(30, 15);
            panel8.Name = "panel8";
            panel8.Padding = new Padding(1, 0, 0, 0);
            panel8.Size = new Size(563, 367);
            panel8.TabIndex = 11;
            panel8.Paint += panel8_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.medi;
            pictureBox2.Location = new Point(260, 183);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(303, 184);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 14;
            pictureBox2.TabStop = false;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(12, 196);
            label26.Name = "label26";
            label26.Size = new Size(77, 40);
            label26.TabIndex = 13;
            label26.Text = "Select \r\nquantity >";
            // 
            // Qantitybox
            // 
            Qantitybox.FormattingEnabled = true;
            Qantitybox.Items.AddRange(new object[] { "500mg", "100mg", "50mg", "other" });
            Qantitybox.Location = new Point(104, 210);
            Qantitybox.Name = "Qantitybox";
            Qantitybox.Size = new Size(125, 28);
            Qantitybox.TabIndex = 2;
            Qantitybox.SelectedIndexChanged += Qantitybox_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(225, 10);
            label22.Name = "label22";
            label22.Size = new Size(160, 23);
            label22.TabIndex = 1;
            label22.Text = "Add new medicince";
            // 
            // panel9
            // 
            panel9.BackColor = SystemColors.ActiveCaption;
            panel9.Controls.Add(numericUpDown1);
            panel9.Controls.Add(label27);
            panel9.Controls.Add(billptntxt);
            panel9.Controls.Add(billProcessbtn);
            panel9.Controls.Add(label30);
            panel9.Controls.Add(label29);
            panel9.Controls.Add(label28);
            panel9.Controls.Add(billinfotxt);
            panel9.Location = new Point(157, 24);
            panel9.Name = "panel9";
            panel9.Size = new Size(689, 457);
            panel9.TabIndex = 15;
            panel9.Paint += panel9_Paint;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(227, 200);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(218, 27);
            numericUpDown1.TabIndex = 9;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(264, 73);
            label27.Name = "label27";
            label27.Size = new Size(102, 20);
            label27.TabIndex = 3;
            label27.Text = "Billing Details";
            // 
            // billptntxt
            // 
            billptntxt.Location = new Point(227, 128);
            billptntxt.Name = "billptntxt";
            billptntxt.Size = new Size(218, 27);
            billptntxt.TabIndex = 8;
            // 
            // billProcessbtn
            // 
            billProcessbtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            billProcessbtn.Location = new Point(511, 191);
            billProcessbtn.Name = "billProcessbtn";
            billProcessbtn.Padding = new Padding(7, 0, 0, 0);
            billProcessbtn.Size = new Size(121, 54);
            billProcessbtn.TabIndex = 7;
            billProcessbtn.Text = "Procces bill";
            billProcessbtn.UseVisualStyleBackColor = true;
            billProcessbtn.Click += billProcessbtn_Click;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label30.Location = new Point(69, 282);
            label30.Name = "label30";
            label30.Size = new Size(152, 20);
            label30.TabIndex = 6;
            label30.Text = "Descharge Condition";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label29.Location = new Point(59, 202);
            label29.Name = "label29";
            label29.Size = new Size(162, 20);
            label29.TabIndex = 5;
            label29.Text = "Days spend in hospital";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label28.Location = new Point(99, 128);
            label28.Name = "label28";
            label28.Size = new Size(98, 20);
            label28.TabIndex = 4;
            label28.Text = "Pation Name";
            // 
            // billinfotxt
            // 
            billinfotxt.Location = new Point(227, 279);
            billinfotxt.Name = "billinfotxt";
            billinfotxt.Size = new Size(218, 27);
            billinfotxt.TabIndex = 2;
            // 
            // panel10
            // 
            panel10.BackColor = SystemColors.ActiveCaption;
            panel10.Controls.Add(panel11);
            panel10.Location = new Point(157, 24);
            panel10.Name = "panel10";
            panel10.Size = new Size(689, 541);
            panel10.TabIndex = 10;
            panel10.Paint += panel10_Paint;
            // 
            // panel11
            // 
            panel11.BackColor = SystemColors.ButtonFace;
            panel11.BorderStyle = BorderStyle.Fixed3D;
            panel11.Controls.Add(label36);
            panel11.Controls.Add(dateTimePicker1);
            panel11.Controls.Add(label35);
            panel11.Controls.Add(outPrice);
            panel11.Controls.Add(outcondition);
            panel11.Controls.Add(outname);
            panel11.Controls.Add(label34);
            panel11.Controls.Add(label33);
            panel11.Controls.Add(label32);
            panel11.Controls.Add(label31);
            panel11.Location = new Point(142, 49);
            panel11.Name = "panel11";
            panel11.Size = new Size(401, 443);
            panel11.TabIndex = 0;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.BackColor = Color.Lime;
            label36.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label36.Location = new Point(146, 366);
            label36.Name = "label36";
            label36.Size = new Size(81, 20);
            label36.TabIndex = 10;
            label36.Text = "Sucssesfull";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(130, 289);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 9;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new Point(36, 294);
            label35.Name = "label35";
            label35.Size = new Size(41, 20);
            label35.TabIndex = 7;
            label35.Text = "Date";
            // 
            // outPrice
            // 
            outPrice.BorderStyle = BorderStyle.None;
            outPrice.Location = new Point(177, 240);
            outPrice.Name = "outPrice";
            outPrice.Size = new Size(125, 20);
            outPrice.TabIndex = 6;
            outPrice.TextChanged += outPrice_TextChanged;
            // 
            // outcondition
            // 
            outcondition.BorderStyle = BorderStyle.None;
            outcondition.Location = new Point(177, 185);
            outcondition.Name = "outcondition";
            outcondition.Size = new Size(174, 20);
            outcondition.TabIndex = 5;
            outcondition.TextChanged += outcondition_TextChanged;
            // 
            // outname
            // 
            outname.BorderStyle = BorderStyle.None;
            outname.Location = new Point(175, 137);
            outname.Name = "outname";
            outname.Size = new Size(207, 20);
            outname.TabIndex = 4;
            outname.TextChanged += outname_TextChanged;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(30, 239);
            label34.Name = "label34";
            label34.Size = new Size(102, 20);
            label34.TabIndex = 3;
            label34.Text = "Finall Price Rs.";
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(30, 191);
            label33.Name = "label33";
            label33.Size = new Size(123, 20);
            label33.TabIndex = 2;
            label33.Text = "Patient Condition";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(30, 139);
            label32.Name = "label32";
            label32.Size = new Size(98, 20);
            label32.TabIndex = 1;
            label32.Text = "Patient Name";
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label31.Location = new Point(100, 28);
            label31.Name = "label31";
            label31.Size = new Size(196, 44);
            label31.TabIndex = 0;
            label31.Text = "Example Hospitals\r\n       Negombo\r\n";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // Dashbord
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(858, 1055);
            Controls.Add(panel10);
            Controls.Add(panel9);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(Homebtn);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(Billingbtn);
            Controls.Add(Invenbtn);
            Controls.Add(Docbtn);
            Controls.Add(Plistbtn);
            Controls.Add(AddPbtn);
            Name = "Dashbord";
            Text = "Dashbord";
            Load += Dashbord_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)entgrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)surgengrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardiogrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)physyGrid).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)inventoryView2).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Medicineview).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            panel10.ResumeLayout(false);
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button AddPbtn;
        private Button Plistbtn;
        private Button Docbtn;
        private Button Invenbtn;
        private Button Billingbtn;
        private ImageList imageList1;
        private Label label1;
        private Button Homebtn;
        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox NameTB;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private Button Addbtn;
        private ComboBox comboBox1;
        private TextBox AddresTB;
        private TextBox DOBTB;
        private TextBox ContactTB;
        private Label label8;
        private TextBox Desitbl;
        private Panel panel2;
        
        private Label label9;
        private DataGridView dataGridView1;
        private Panel panel3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label10;
        private Panel panel4;
        private Label label11;
        private Button DocADDbtn;
        private TextBox DocID;
        private Label label12;
        private Label label13;
        private TextBox DocName;
        private ComboBox DspesioBOx;
        private DataGridView physyGrid;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private DataGridView entgrid;
        private DataGridView surgengrid;
        private DataGridView cardiogrid;
        private Panel panel5;
        private Button AddPhamacybtn;
        private Button AddConsumebtn;
        private Panel panel6;
        private Label label21;
        private Label label20;
        private Label label19;
        private TextBox inventcount;
        private Button inventadd;
        private ComboBox InventBox2;
        private DataGridView inventoryView2;
        private Panel panel7;
        private TextBox Mediprice;
        private TextBox supname;
        private TextBox tabletname;
        private Label label22;
        private Button mediADDbtn;
        private Label label25;
        private Label label24;
        private Label label23;
        private Panel panel8;
        private DataGridView Medicineview;
        private Label label26;
        private ComboBox Qantitybox;
        private PictureBox pictureBox2;
        private Panel panel9;
        private Label label30;
        private Label label29;
        private Label label28;
        private Label label27;
        private TextBox billinfotxt;
        private Button billProcessbtn;
        private TextBox billptntxt;
        private NumericUpDown numericUpDown1;
        private Panel panel10;
        private Panel panel11;
        private Label label31;
        private TextBox outPrice;
        private TextBox outcondition;
        private TextBox outname;
        private Label label34;
        private Label label33;
        private Label label32;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label label35;
        private DateTimePicker dateTimePicker1;
        private Label label36;
    }
}