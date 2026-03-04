using System.Runtime.Serialization;

namespace UniversitySystem.Models {
    public class Person {
        private string firstName = "";
        private string lastName = "";
        private int age;
        public string FirstName {
            get { return firstName; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                    firstName = value;
            }
        }
        public string LastName {
            get { return lastName; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                    lastName = value;
            }
        }
        public int Age {
            get { return age; }
            set {
                if (value >= 15 && value <= 100)
                    age = value;
            }
        }
        public Person(string firstName, string lastName, int age) {
            FirstName = firstName;
            LastName = lastName;
            Age = age;

        }
        public string GetFullName() {
            return $"{FirstName} {LastName}";
        }
    }
}