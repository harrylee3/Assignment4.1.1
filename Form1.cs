namespace Assignment4._1._1
{
    public partial class Form1 : Form
    {
        Dictionary<string, Person> addressBook;

        public Form1()
        {
            InitializeComponent();

            addressBook = GetAddressBook();
            dataGridView1.DataSource = addressBook.Values.ToList();
        }

        public static Dictionary<string, Person> GetAddressBook()
        {
            Dictionary<string, Person> addBook = new Dictionary<string, Person>
            {
                { "John Doe", new Person("John", "Doe", "123 Main St", "(345) 555-1234", "(245) 555-5678") },
                { "Jane Smith", new Person("Jane", "Smith", "456 Oak Ave", "(756) 555-8765", "(354) 555-4321") },
                { "Alice Johnson", new Person("Alice", "Johnson", "789 Pine Rd", "(204) 555-2468", "(144) 555-1357") },
                { "Bob Brown", new Person("Bob", "Brown", "321 Maple Ln", "(850) 555-9753", "(035) 555-8642") }
            };

            return addBook;
        }
        public class Person
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address { get; set; }
            public string MobilePhoneNumber { get; set; }
            public string WorkPhoneNumber { get; set; }
            public Person(string firstName, string lastNaame, string address, string mobilePhoneNumber, string workPhoneNumber)
            {
                FirstName = firstName;
                LastName = lastNaame;
                Address = address;
                MobilePhoneNumber = mobilePhoneNumber;
                WorkPhoneNumber = workPhoneNumber;
            }
        }

        private void addPersonButton_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(addressTextBox.Text) ||
                string.IsNullOrWhiteSpace(mobileNumTextBox.Text) ||
                string.IsNullOrWhiteSpace(workNumTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // Check if mobile and work numbers are valid
            else if (!int.TryParse(mobileNumTextBox.Text, out _) ||
                     !int.TryParse(workNumTextBox.Text, out _) ||
                     mobileNumTextBox.TextLength != 10 ||
                     workNumTextBox.TextLength != 10)
            {
                MessageBox.Show("Mobile or work number is invalid! Please enter a 10 digit number!");
                return;
            }

            string nameString = $"{firstNameTextBox.Text} {lastNameTextBox.Text}";
            string firstName = firstNameTextBox.Text;
            string lastName = lastNameTextBox.Text;
            string address = addressTextBox.Text;
            string mobileNum = $"({mobileNumTextBox.Text.Substring(0, 3)}) {mobileNumTextBox.Text.Substring(3, 3)}-{mobileNumTextBox.Text.Substring(6, 4)}";
            string workNum = $"({workNumTextBox.Text.Substring(0, 3)}) {workNumTextBox.Text.Substring(3, 3)}-{workNumTextBox.Text.Substring(6, 4)}";
            addressBook.Add(nameString, new Person(firstName, lastName, address, mobileNum, workNum));
            resultLabel.Text = "New entry added successfully!";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = addressBook.Values.ToList();
        }

        private void deletePersonButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying dictionary
                var selectedEntry = (Person)dataGridView1.SelectedRows[0].DataBoundItem;
                string selectedEntryKey = $"{selectedEntry.FirstName} {selectedEntry.LastName}";
                // Remove the item from the List
                // Assuming your BindingList is named 'studentList'
                addressBook.Remove(selectedEntryKey);
                resultLabel.Text = "Entry deleted successfully!";
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = addressBook.Values.ToList();
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to delete.");
                return;
            }
        }

        private void searchPersonButton_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                MessageBox.Show("Please fill in search field.");
                return;
            }
            else if (addressBook.ContainsKey(searchTextBox.Text))
            {
                var person = addressBook[searchTextBox.Text];
                MessageBox.Show($"""
                    Search Results: 
                    {person.FirstName} {person.LastName} 
                    Address: {person.Address} 
                    Mobile Phone: {person.MobilePhoneNumber} 
                    Work Phone: {person.WorkPhoneNumber}
                    """);
            }
            else
            {
                MessageBox.Show("No entry found!");
            }
        }
    }
}
