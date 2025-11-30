using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Anthima
{
    public partial class Dashbord : Form
    {
        public Dashbord()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Homebtn_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;

        }

        private void AddPbtn_Click(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel1.Visible = true;
            panel3.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;


        }

        private void Plistbtn_Click(object sender, EventArgs e)
        {

            panel1.Visible = false;
            panel2.Visible = true;
            panel3.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;


        }

        private void Docbtn_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = true;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;
        }

        private void Invenbtn_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel5.Visible = true;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;
        }

        private void Billingbtn_Click(object sender, EventArgs e)
        {
            panel9.Visible = true;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel6.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;

            panel10.Visible = false;


        }

        private void NameTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void ContactTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DOBTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddresTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            string Rname = NameTB.Text;
            string Rcntact = ContactTB.Text;
            string Rgender = comboBox1.Text;
            string Rdob = DOBTB.Text;
            string Raddres = AddresTB.Text;
            string Rdise = Desitbl.Text;

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");



            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into RgstrTable values('" + Rname + "','" + Rcntact + "','" + Rgender + "','" + Rdob + "','" + Raddres + "','" + Rdise + "')";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);


            MessageBox.Show("Patient Adding Sucsessfull");

            NameTB.Clear();
            ContactTB.Clear();
            comboBox1.ResetText();
            DOBTB.Clear();
            AddresTB.Clear();
            Desitbl.Clear();


        }

        private void Dashbord_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel6.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;
            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;
        }

        private void Desitbl_TextChanged(object sender, EventArgs e)
        {

        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM RgstrTable", con);
            DataTable dtbl = new DataTable();
            conD.Fill(dtbl);

            dataGridView1.DataSource = dtbl;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DocADDbtn_Click(object sender, EventArgs e)
        {
            string DocNameC = DocName.Text;
            string DocidC = DocID.Text;
            string DocSpeC = DspesioBOx.Text;

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into Doc_Table values('" + DocNameC + "','" + DocidC + "','" + DocSpeC + "')";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);


            MessageBox.Show("Doctor Adding Sucsessfull");

            DocName.Clear();
            DocID.Clear();
            DspesioBOx.ResetText();



        }

        private void panel3_Paint(object sender, PaintEventArgs e)  //Cardiologist
                                                                    //Physiotherapist
                                                                    //Surgeon
                                                                    //ENT
                                                                    //Radiologist

        {
            {
                //Physiotherapist
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
                con.Open();
                SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM Doc_Table WHERE Doc_Specialization='Physiotherapist'", con);
                DataTable dtbl = new DataTable();
                conD.Fill(dtbl);

                physyGrid.DataSource = dtbl;
            }

            {
                //cardio
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
                con.Open();
                SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM Doc_Table WHERE Doc_Specialization='Cardiologist'", con);
                DataTable dtbl = new DataTable();
                conD.Fill(dtbl);

                cardiogrid.DataSource = dtbl;
            }
            {
                //surgon
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
                con.Open();
                SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM Doc_Table WHERE Doc_Specialization='Surgeon'", con);
                DataTable dtbl = new DataTable();
                conD.Fill(dtbl);

                surgengrid.DataSource = dtbl;
            }
            {
                //ent
                SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
                con.Open();
                SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM Doc_Table WHERE Doc_Specialization='ENT'", con);
                DataTable dtbl = new DataTable();
                conD.Fill(dtbl);

                entgrid.DataSource = dtbl;
            }











        }

        private void physyGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cardiogrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void surgengrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void entgrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddConsumebtn_Click(object sender, EventArgs e)
        {
            panel6.Visible = true;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;

            panel5.Visible = false;

            panel7.Visible = false;
            panel8.Visible = false;
            panel9.Visible = false;


        }

        private void AddPhamacybtn_Click(object sender, EventArgs e)
        {
            panel7.Visible = true;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel6.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;

            panel8.Visible = false;
            panel9.Visible = false;
            panel10.Visible = false;

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void inventadd_Click(object sender, EventArgs e)
        {

            string InvenItem = InventBox2.Text;
            string Inventcount = inventcount.Text;


            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into consumeTable values('" + InvenItem + "','" + Inventcount + "')";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);


            MessageBox.Show("Item Adding Sucsessfull");

            InventBox2.ResetText();
            inventcount.Clear();



        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM consumeTable", con);
            DataTable dtbl = new DataTable();
            conD.Fill(dtbl);

            inventoryView2.DataSource = dtbl;



        }



        private void bedpantxt_TextChanged(object sender, EventArgs e)
        {


        }

        private void inventoryView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void Mediprice_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");
            con.Open();
            SqlDataAdapter conD = new SqlDataAdapter("SELECT * FROM MediTable", con);
            DataTable dtbl = new DataTable();
            conD.Fill(dtbl);

            Medicineview.DataSource = dtbl;
        }

        private void mediADDbtn_Click(object sender, EventArgs e)
        {
            string MDname = tabletname.Text;
            string MDsupplier = supname.Text;
            string MDprice = Mediprice.Text;
            string MDq = Qantitybox.Text;


            SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");



            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.Connection = con;
            cmd.CommandText = "insert into MediTable values('" + MDname + "','" + MDsupplier + "','" + MDprice + "','" + MDq + "')";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adapter.Fill(ds);


            MessageBox.Show("Medicince Adding Sucsessfull");

            tabletname.Clear();
            supname.Clear();
            Qantitybox.ResetText();


        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Qantitybox_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void Medicineview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void billProcessbtn_Click(object sender, EventArgs e)
        {
            panel10.Visible = true;

            // Try to parse the input value
            if (int.TryParse(numericUpDown1.Text, out int inputValue))
            {
                int result = inputValue * 50000;
                outPrice.Text = result.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid integer value.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            outname.Text= billptntxt.Text ;
             outcondition.Text= billinfotxt.Text ;


        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void outPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void outname_TextChanged(object sender, EventArgs e)
        {

        }

        private void outcondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void billptntxt_TextChanged(object sender, EventArgs e)
        {

        }



        //SqlConnection con = new SqlConnection("Data Source=DESKTOP-MKM06C9\\SQLEXPRESS01;Initial Catalog=HMSDb;Integrated Security=True;Trust Server Certificate=True");



        //con.Open();
        //SqlCommand cmd = con.CreateCommand();
        //cmd.Connection = con;

        //SqlDataAdapter adapter = new SqlDataAdapter(cmd);
        //DataSet ds = new DataSet();
        //adapter.Fill(ds);
        //dataGridView2.DataSource = ds.Tables[0];
    }
}

