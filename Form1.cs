namespace FormsStudent
{
    public partial class Form1 : Form
    {
        private Student student1;
        private Student student2;
        private Student student3;
        public Form1()
        {
            InitializeComponent();

            student1 = new Student();
            student2 = new Student("Анна");
            student3 = new Student("Егор", 20);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = student1.PrintInfo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = student2.PrintInfo();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text= student3.PrintInfo();
        }
    }
}
