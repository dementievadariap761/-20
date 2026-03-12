using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20.N
{
    public class StudyingState : IStudentState
    {
        public void StartStudy(Student student)
        {
            MessageBox.Show("Студент вже навчається.");
        }

        public void PassCourse(Student student)
        {
            student.ChangeState(new PassedState());
        }

        public void FailCourse(Student student)
        {
            student.ChangeState(new FailedState());
        }

        public void Expel(Student student)
        {
            student.ChangeState(new ExpelledState());
        }

        public string GetStatus()
        {
            return "Навчається";
        }
    }
}
