using System.Windows.Forms;

namespace c__first
{
    public partial class studint : Form
    {
        public studint()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string emil = textBox2.Text;
            string paswword = textBox4.Text;
            string age = textBox3.Text;
            string  chick = "";
            foreach (var item in checkedListBox1.CheckedItems)
            {
                 chick += item.ToString() + "\n";
            }
            Boolean n = true;
            while (n) {
                if (!int.TryParse(age, out int age1))
                {
                    MessageBox.Show("الرجاء إدخال رقم صالح للعمر");
                    return; 
                }
                n = false;


            }
            


                string sex;
                if (rdmale.Checked)
                {
                    sex = "male";
                }
                else if (rdfemale.Checked)
                {
                    sex = "female";
                }
                else
                {
                    sex = "لم يتم اختيار أي خيار";
                }
                MessageBox.Show("name: " + name + "email: " + emil + "\nemail: " + paswword + "\nage: " + age + "\nsex is =" + sex+ "\n "+chick);

            }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void t1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
    

