using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab20.N
{
    public class RegisteredState : IStudentState
    {
        public void StartStudy(Student student)
        {
            student.ChangeState(new StudyingState());
        }

        public void PassCourse(Student student)
        {
            MessageBox.Show("Студент ще не почав навчання.");
        }

        public void FailCourse(Student student)
        {
            MessageBox.Show("Студент ще не почав навчання.");
        }

        public void Expel(Student student)
        {
            student.ChangeState(new ExpelledState());
        }

        public string GetStatus()
        {
            return "Зареєстрований";
        }
    }
}
