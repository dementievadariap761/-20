using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab20.N
{
    public class Student
    {
        private IStudentState state;

        public Student()
        {
            state = new RegisteredState();
        }

        public void ChangeState(IStudentState newState)
        {
            state = newState;
        }

        public string GetState()
        {
            return state.GetStatus();
        }

        public void StartStudy()
        {
            state.StartStudy(this);
        }

        public void PassCourse()
        {
            state.PassCourse(this);
        }

        public void FailCourse()
        {
            state.FailCourse(this);
        }

        public void Expel()
        {
            state.Expel(this);
        }
    }
}
