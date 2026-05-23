namespace CashierApplicaion
{
    public partial class Form1 : Form
    {
        DiscountedItem item;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            double payment = Convert.ToDouble(textBox5.Text);
            item.setPayment(payment);

            double change = item.getChange();
            label9.Text = change.ToString("C");


            MessageBox.Show("Your change is: " + change.ToString("C"),
                            "Transaction Complete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {



            string name = textBox1.Text;
            double price = Convert.ToDouble(textBox2.Text);
            int quantity = Convert.ToInt32(textBox4.Text);
            double discount = Convert.ToDouble(textBox3.Text);


            item = new DiscountedItem(name, price, quantity, discount);

            label8.Text = item.getTotalPrice().ToString("C2");

            
            MessageBox.Show("Total Amount: " + item.getTotalPrice().ToString("C2"),
                            "Computation Result",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


