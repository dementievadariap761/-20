using lab20.N;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UpdateState();
        }
        Student student = new Student();
        private void UpdateState()
        {
            labelState.Text = student.GetState();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            student.StartStudy();
            UpdateState();
        }

        private void btnPass_Click(object sender, EventArgs e)
        {
            student.PassCourse();
            UpdateState();
        }

        private void btnFail_Click(object sender, EventArgs e)
        {
            student.FailCourse();
            UpdateState();
        }

        private void btnExpel_Click(object sender, EventArgs e)
        {
            student.Expel();
            UpdateState();
        }
    }
}
