using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20.N
{
    public class ExpelledState : IStudentState
    {
        public void StartStudy(Student student)
        {
            MessageBox.Show("Студента відраховано.");
        }

        public void PassCourse(Student student)
        {
            MessageBox.Show("Студента відраховано.");
        }

        public void FailCourse(Student student)
        {
            MessageBox.Show("Студента відраховано.");
        }

        public void Expel(Student student)
        {
            MessageBox.Show("Студент вже відрахований.");
        }

        public string GetStatus()
        {
            return "Відрахований";
        }
    }
}
