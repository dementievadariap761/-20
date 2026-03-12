using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab20.N
{
    public interface IStudentState
    {
        void StartStudy(Student student);
        void PassCourse(Student student);
        void FailCourse(Student student);
        void Expel(Student student);
        string GetStatus();
    }
}
