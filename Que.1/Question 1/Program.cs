using System;
using System.Collections.Generic;

// Contact class with encapsulation and properties
class Contact
{
    // Private fields
    private string firstName;
    private string lastName;
    private string company;
    private string mobileNumber;
    private string email;
    private string birthdate;

    // Public properties with validation
    public string FirstName
    {
        get { return firstName; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                firstName = value;
        }
    }

    public string LastName
    {
        get { return lastName; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                lastName = value;
        }
    }

    public string Company
    {
        get { return company; }
        set { company = value; }
    }

    public string MobileNumber
    {
        get { return mobileNumber; }
        set
        {
            if (IsValidMobile(value))
                mobileNumber = value;
        }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public string Birthdate
    {
        get { return birthdate; }
        set { birthdate = value; }
    }

    // Constructor - Method Overloading
    public Contact()
    {
    }

    // Constructor with parameters - Method Overloading
    public Contact(string fn, string ln, string comp, string mobile, string em, string bd)
    {
        FirstName = fn;
        LastName = ln;
        Company = comp;
        MobileNumber = mobile;
        Email = em;
        Birthdate = bd;
    }

    // Validate mobile number (9 digits, positive, non-zero)
    private bool IsValidMobile(string mobile)
    {
        if (string.IsNullOrEmpty(mobile))
            return false;

        if (mobile.Length != 9)
            return false;

        foreach (char c in mobile)
        {
            if (!char.IsDigit(c))
                return false;
        }

        if (mobile[0] == '0')
            return false;

        return true;
    }

    // Display contact - Method Overloading
    public void Display()
    {
        Console.WriteLine("First Name: " + FirstName);
        Console.WriteLine("Last Name: " + LastName);
        Console.WriteLine("Company: " + Company);
        Console.WriteLine("Mobile: " + MobileNumber);
        Console.WriteLine("Email: " + Email);
        Console.WriteLine("Birthdate: " + Birthdate);
    }

    // Display summary - Method Overloading
    public void Display(bool summary)
    {
        if (summary)
        {
            Console.WriteLine(FirstName + " " + LastName + " - " + MobileNumber);
        }
        else
        {
            Display();
        }
    }
}

// ContactBook class with Object Relationship (has-a relationship with Contact)
class ContactBook
{
    // Private field - Encapsulation
    private List<Contact> contacts;

    // Property
    public int Count
    {
        get { return contacts.Count; }
    }

    // Constructor
    public ContactBook()
    {
        contacts = new List<Contact>();
        LoadInitialContacts();
    }

    // Load 20 initial contacts
    private void LoadInitialContacts()
    {
        contacts.Add(new Contact("ahmed", "ali", "Tech Co", "871111111", "ahmed@mail.ie", "1 Jan 1990"));
        contacts.Add(new Contact("luqman", "muhammad", "Bank", "872222222", "luqman@mail.ie", "2 Feb 1991"));
        contacts.Add(new Contact("ali", "wajaid", "Shop", "873333333", "ali@mail.ie", "3 Mar 1992"));
        contacts.Add(new Contact("Lisa", "Murphy", "School", "874444444", "lisa@mail.ie", "4 Apr 1993"));
        contacts.Add(new Contact("Jack", "Walsh", "Hospital", "875555555", "jack@mail.ie", "5 May 1994"));
        contacts.Add(new Contact("Emma", "Lynch", "Office", "876666666", "emma@mail.ie", "6 Jun 1995"));
        contacts.Add(new Contact("Bob", "Casey", "Store", "877777777", "bob@mail.ie", "7 Jul 1996"));
        contacts.Add(new Contact("Kate", "Barry", "Cafe", "878888888", "kate@mail.ie", "8 Aug 1997"));
        contacts.Add(new Contact("Mike", "Flynn", "Gym", "879999999", "mike@mail.ie", "9 Sep 1998"));
        contacts.Add(new Contact("Ann", "Quinn", "Hotel", "861111111", "ann@mail.ie", "10 Oct 1999"));
        contacts.Add(new Contact("Pat", "Doyle", "Lab", "862222222", "pat@mail.ie", "11 Nov 1990"));
        contacts.Add(new Contact("Jane", "Burns", "Salon", "863333333", "jane@mail.ie", "12 Dec 1991"));
        contacts.Add(new Contact("Dan", "Brady", "Garage", "864444444", "dan@mail.ie", "13 Jan 1992"));
        contacts.Add(new Contact("Sara", "Hayes", "Farm", "865555555", "sara@mail.ie", "14 Feb 1993"));
        contacts.Add(new Contact("Paul", "Power", "Factory", "866666666", "paul@mail.ie", "15 Mar 1994"));
        contacts.Add(new Contact("Ruth", "Moore", "Library", "867777777", "ruth@mail.ie", "16 Apr 1995"));
        contacts.Add(new Contact("Luke", "Ward", "Park", "868888888", "luke@mail.ie", "17 May 1996"));
        contacts.Add(new Contact("Amy", "King", "Mall", "869999999", "amy@mail.ie", "18 Jun 1997"));
        contacts.Add(new Contact("Joe", "Dunn", "Cinema", "851111111", "joe@mail.ie", "19 Jul 1998"));
        contacts.Add(new Contact("Sue", "Fox", "Zoo", "852222222", "sue@mail.ie", "20 Aug 1999"));

        Console.WriteLine("20 contacts loaded successfully!\n");
    }

    // Add contact
    public void AddContact(Contact contact)
    {
        if (contact != null)
        {
            contacts.Add(contact);
        }
    }

    // Get all contacts
    public List<Contact> GetAllContacts()
    {
        return contacts;
    }

    // Get contact by index
    public Contact GetContact(int index)
    {
        if (index >= 0 && index < contacts.Count)
        {
            return contacts[index];
        }
        return null;
    }

    // Update contact
    public bool UpdateContact(int index, Contact newContact)
    {
        if (index >= 0 && index < contacts.Count && newContact != null)
        {
            contacts[index] = newContact;
            return true;
        }
        return false;
    }

    // Delete contact
    public bool DeleteContact(int index)
    {
        if (index >= 0 && index < contacts.Count)
        {
            contacts.RemoveAt(index);
            return true;
        }
        return false;
    }

    // Display all contacts
    public void DisplayAll()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts.");
            return;
        }

        for (int i = 0; i < contacts.Count; i++)
        {
            Console.Write((i + 1) + ". ");
            contacts[i].Display(true);
        }
    }
}

// Main Program
class Program
{
    static ContactBook contactBook = new ContactBook();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Main Menu ---");
            Console.WriteLine("1: Add Contact");
            Console.WriteLine("2: Show All Contacts");
            Console.WriteLine("3: Show Contact Details");
            Console.WriteLine("4: Update Contact");
            Console.WriteLine("5: Delete Contact");
            Console.WriteLine("0: Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                AddContact();
            }
            else if (choice == "2")
            {
                ShowAll();
            }
            else if (choice == "3")
            {
                ShowDetails();
            }
            else if (choice == "4")
            {
                UpdateContact();
            }
            else if (choice == "5")
            {
                DeleteContact();
            }
            else if (choice == "0")
            {
                Console.WriteLine("Goodbye!");
                break;
            }
        }
    }

    static void AddContact()
    {
        Console.WriteLine("\n--- Add Contact ---");

        Console.Write("First Name: ");
        string fn = Console.ReadLine();

        Console.Write("Last Name: ");
        string ln = Console.ReadLine();

        Console.Write("Company: ");
        string comp = Console.ReadLine();

        string mobile = "";
        while (true)
        {
            Console.Write("Mobile (9 digits, no leading zero): ");
            mobile = Console.ReadLine();

            if (mobile.Length == 9 && mobile[0] != '0')
            {
                bool valid = true;
                foreach (char c in mobile)
                {
                    if (!char.IsDigit(c))
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid)
                    break;
            }
            Console.WriteLine("Invalid! Must be 9 digits, no leading zero.");
        }

        Console.Write("Email: ");
        string em = Console.ReadLine();

        Console.Write("Birthdate: ");
        string bd = Console.ReadLine();

        Contact newContact = new Contact(fn, ln, comp, mobile, em, bd);
        contactBook.AddContact(newContact);
        Console.WriteLine("Contact added!");
    }

    static void ShowAll()
    {
        Console.WriteLine("\n--- All Contacts (" + contactBook.Count + ") ---");
        contactBook.DisplayAll();
    }

    static void ShowDetails()
    {
        Console.WriteLine("\n--- Contact Details ---");
        if (contactBook.Count == 0)
        {
            Console.WriteLine("No contacts.");
            return;
        }

        contactBook.DisplayAll();
        Console.Write("\nEnter number: ");
        int num = int.Parse(Console.ReadLine()) - 1;

        Contact c = contactBook.GetContact(num);
        if (c != null)
        {
            Console.WriteLine();
            c.Display();
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }

    static void UpdateContact()
    {
        Console.WriteLine("\n--- Update Contact ---");
        if (contactBook.Count == 0)
        {
            Console.WriteLine("No contacts.");
            return;
        }

        contactBook.DisplayAll();
        Console.Write("\nEnter number: ");
        int num = int.Parse(Console.ReadLine()) - 1;

        Contact c = contactBook.GetContact(num);
        if (c != null)
        {
            Console.Write("First Name: ");
            string fn = Console.ReadLine();

            Console.Write("Last Name: ");
            string ln = Console.ReadLine();

            Console.Write("Company: ");
            string comp = Console.ReadLine();

            string mobile = "";
            while (true)
            {
                Console.Write("Mobile (9 digits, no leading zero): ");
                mobile = Console.ReadLine();

                if (mobile.Length == 9 && mobile[0] != '0')
                {
                    bool valid = true;
                    foreach (char c2 in mobile)
                    {
                        if (!char.IsDigit(c2))
                        {
                            valid = false;
                            break;
                        }
                    }
                    if (valid)
                        break;
                }
                Console.WriteLine("Invalid! Must be 9 digits, no leading zero.");
            }

            Console.Write("Email: ");
            string em = Console.ReadLine();

            Console.Write("Birthdate: ");
            string bd = Console.ReadLine();

            Contact updated = new Contact(fn, ln, comp, mobile, em, bd);
            if (contactBook.UpdateContact(num, updated))
            {
                Console.WriteLine("Updated!");
            }
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }

    static void DeleteContact()
    {
        Console.WriteLine("\n--- Delete Contact ---");
        if (contactBook.Count == 0)
        {
            Console.WriteLine("No contacts.");
            return;
        }

        contactBook.DisplayAll();
        Console.Write("\nEnter number: ");
        int num = int.Parse(Console.ReadLine()) - 1;

        if (contactBook.DeleteContact(num))
        {
            Console.WriteLine("Deleted!");
        }
        else
        {
            Console.WriteLine("Invalid number!");
        }
    }
}