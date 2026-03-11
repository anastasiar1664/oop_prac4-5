using UniversitySystem.Models;
namespace UniversitySystem.Services
{
    public class GroupService
    {
        private string groupName;
        private string direction;
        private List<Student> students;
        public string GroupName
        {
            get { return direction; }
        }
        public GroupService(string groupName, string direction)
        {
            this.groupName = groupName;
            this.direction = direction;
            students = new List<Student>();
        }
        public void AddStudent(Student student)
        {
            students.Add(student);
        }
        public bool RemoveStudent(string lastName)
        {
            Student? studentToRemove = null;
            foreach (Student student in students)
            {
                if (student.LastName.ToLower() == lastName.ToLower())
                {
                    studentToRemove = student;
                    break;
                }
                if (studentToRemove != null)
                {
                    students.Remove(studentToRemove);
                    return true;
                }
            }
            return false;
        }
        public Student? FindStudent(string lastName)
        {
            foreach (Student student in students)
            {
                if (student.LastName.ToLower() == lastName.ToLower())
                {
                    return student;
                }
            }
            return null;
        }
        public List<Student> GetAllStudents()
        {
            return new List<Student>(students);
        }
        public int GetStudentCount()
        {
            return students.Count;
        }
        public List<Student> GetScholarshipStudents()
        {
            List<Student> result = new List<Student>();
            foreach (Student student in students)
            {
                if (student.CanGetScholarship())
                {
                    result.Add(student);
                }
            }
            return result;
        }
        public double GetGroupAverageGrade()
        {
            if (students.Count == 0)
                return 0;
            double sum = 0;
            foreach (Student student in students)
            {
                sum += student.AverageGrade;
            }
            return sum / students.Count;
        }
        public Student? GetBestStudent()
        {
            if (students.Count == 0)
                return null;
            Student best = students[0];
            foreach (Student student in students)
            {
                if (student.AverageGrade > best.AverageGrade)
                {
                    best = student;
                }
            }
            return best;
        }
        public Dictionary<StudentStatus, int> GetStatusStatistics()
        {
            Dictionary<StudentStatus, int> stats = [];
            stats[StudentStatus.Active] = 0;
            stats[StudentStatus.AcademicLeave] = 0;
            stats[StudentStatus.Expelled] = 0;
            stats[StudentStatus.Graduated] = 0;
            foreach (Student student in students)
            {
                stats[student.Status]++;
            }
            return stats;
        }

    }
}
