using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20.N
{
    public class FailedState : IStudentState
    {
        public void StartStudy(Student student)
        {
            student.ChangeState(new StudyingState());
        }

        public void PassCourse(Student student)
        {
            student.ChangeState(new PassedState());
        }

        public void FailCourse(Student student)
        {
            MessageBox.Show("Курс вже не складено.");
        }

        public void Expel(Student student)
        {
            student.ChangeState(new ExpelledState());
        }

        public string GetStatus()
        {
            return "Не склав курс";
        }
    }
}
