namespace StudentManagementSystem
{
    class Student
    {
        private string firstName;
        private string lastName;
        private int groupId;

        public Student(string f, string l, int g)
        {
            firstName = f;
            lastName = l;
            groupId = g;
        }

        public string FirstName { get { return firstName; } }
        public string LastName { get { return lastName; } }
        public int GroupId { get { return groupId; } }
    }
}
