using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20.N
{
    public class PassedState : IStudentState
    {
        public void StartStudy(Student student)
        {
            MessageBox.Show("Курс вже завершено.");
        }

        public void PassCourse(Student student)
        {
            MessageBox.Show("Курс вже складено.");
        }

        public void FailCourse(Student student)
        {
            MessageBox.Show("щьось не то");
        }

        public void Expel(Student student)
        {
            student.ChangeState(new ExpelledState());
        }

        public string GetStatus()
        {
            return "Склав курс";
        }
    }
}
