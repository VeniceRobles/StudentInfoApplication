using System;
using System.Windows.Forms;

namespace StudentNamespace
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        public class StudentInfo {
            private string firstName;
            private string lastName;
            private string studentID;

            public StudentInfo() {
                this.firstName = "no name";
                this.lastName = "no name";
                this.studentID = "no ID";
            }

            public StudentInfo(string fName, string lName, string studID) {
                this.firstName = fName;
                this.lastName = lName;
                this.studentID= studID;
            }

            public string FirstName { 
                get { return this.firstName; } set { this.firstName = value; }
            }
            public string LastName { 
                get{ return this.lastName; } set { this.lastName = value; }
            }
            public string StudentID { 
                get{ return this.studentID; } set { this.studentID = value; }
            }
        }

        private void buttSub_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(
            txtFName.Text,
            txtLName.Text,
            txtStudID.Text
            );

            FirstNameList.Items.Add(student.FirstName);
            LastNameList.Items.Add(student.LastName);
            StudentIDList.Items.Add(student.StudentID);

        }
    }
}
