using _3._3._1;
using System.Collections.Generic;
using System.ComponentModel;

namespace _3._3._1
{
    public partial class Form1 : Form
    {
        BindingList<Student> students = new BindingList<Student>();

        public Form1()
        {
            InitializeComponent();

            dataGridView1.DataSource = students;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            students.Add(new Student());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Student selectedStudent = (Student)dataGridView1.CurrentRow.DataBoundItem;

                if (selectedStudent != null)
                {
                    students.Remove(selectedStudent);
                }
            }
        }
    }
}