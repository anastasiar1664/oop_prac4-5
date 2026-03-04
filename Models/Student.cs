namespace UniversitySystem.Models {
    public class Student : Person {
        private double averageGrade;
        private List<int> grades;
        public string Group { get; set; }
        public StudentStatus Status { get; set; }
        public double AverageGrade {
            get { return averageGrade; }
            private set {
                if (value >= 1 && value <= 5) averageGrade = value;
            }

        }
        public Student(string firstName, string lastName, int age, string group) : base(firstName, lastName, age) {
            Group = group;
            Status = StudentStatus.Active;
            grades = new List<int>();
            AverageGrade = 0;
        }
        public bool AddGrade(int grade) {
            if (grade >= 1 && grade <= 5) {
                grades.Add(grade);
                RecalculateAverage();
                return true;

            }
            return false;
        }
        private void RecalculateAverage() {
            if (grades.Count == 0) {
                AverageGrade = 0;
                return;
            }
            double sum = 0;
            foreach (int grade in grades) {
                sum += grade;
            }
            AverageGrade = sum / grades.Count;
        }
        public int GetGradesCount() {
            return grades.Count;
        }
        public bool CanGetScholarship() {
            return AverageGrade >= 4 && Status == StudentStatus.Active;
        }
        public void ChangeStatus(StudentStatus newStatus) {
            Status = newStatus;
        }
        public List<int> GetGrades() {
            return new List<int>(grades);
        }
        public string GetStatusText() {
            switch (Status) {
                case StudentStatus.Active:
                    return "учится";
                case StudentStatus.AcademicLeave:
                    return "академический отпуск";
                case StudentStatus.Expelled:
                    return "отчислен";
                case StudentStatus.Graduated:
                    return "выпустился";
                default: return "неизвестно";
            }
            
        }
    }
}