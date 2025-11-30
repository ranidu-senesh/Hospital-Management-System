using System.Xml.Linq;

namespace Anthima
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Logname_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Logid_TextChanged(object sender, EventArgs e)
        {

        }

        private void Logingbtn_Click(object sender, EventArgs e)
        {
            string Name = Logname.Text;
            string Pass = Logid.Text;

            if (Name == "Admin" && Pass == "hms")
            {
                // MessageBox.Show("enterd things are correct");
                this.Hide();
                Dashbord Dbrd = new Dashbord();
                Dbrd.Show();


                // MySecond pg= new MySecond();
                //pg.Show();


            }
            else
            {
                MessageBox.Show("you enterd wrong details");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
