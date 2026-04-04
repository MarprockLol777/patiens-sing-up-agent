using System;
using System.Collections.Generic;
using System.Linq;

List<Patient> patients = new List<Patient>();
bool running = true;

Console.WriteLine("Welcome to my Patient Sign-Up System");

while (running)
{
    ShowMenu();

    int choice;

    try
    {
        choice = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Please enter a number!");
        continue;
    }

    switch (choice)
    {
        case 1: AddPatient(); break;
        case 2: ViewPatients(); break;
        case 3: SearchPatient(); break;
        case 4: EditPatient(); break;
        case 5: DeletePatient(); break;
        case 6: running = false; break;
        default: Console.WriteLine("Invalid option"); break;
    }
}

void ShowMenu()
{
    Console.WriteLine(new string('=', 50));
    Console.WriteLine("PATIENT SIGN-UP SYSTEM");
    Console.WriteLine("Marcos Eliu Cuevas Jimenez 2025-1883");
    Console.WriteLine(new string('=', 50));
    Console.WriteLine("1. Register Patient");
    Console.WriteLine("2. View Patients");
    Console.WriteLine("3. Search Patient");
    Console.WriteLine("4. Edit Patient");
    Console.WriteLine("5. Delete Patient");
    Console.WriteLine("6. Exit");
    Console.WriteLine(new string('-', 50));
    Console.Write("Choose option: ");
}

void AddPatient()
{
    int id = patients.Count + 1;

    Console.Write("Name: ");
    string name = Console.ReadLine();

    Console.Write("Cedula: ");
    string cedula = Console.ReadLine();

    Console.Write("Age: ");
    string age = Console.ReadLine();

    Console.Write("Phone: ");
    string phone = Console.ReadLine();

    Console.Write("Disease: ");
    string disease = Console.ReadLine();

    patients.Add(new Patient(id, name, cedula, age, phone, disease));

    Console.WriteLine("Patient registered!");
}

void ViewPatients()
{
    foreach (var p in patients)
    {
        Console.WriteLine($"ID: {p.Id} Name: {p.Name} Cedula: {p.Cedula} Age: {p.Age} Phone: {p.Phone} Disease: {p.Disease}");
    }
}

void SearchPatient()
{
    Console.Write("Enter ID to search: ");
    int id;

    try
    {
        id = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var p = patients.FirstOrDefault(x => x.Id == id);

    if (p != null)
    {
        Console.WriteLine($"Name: {p.Name} Cedula: {p.Cedula} Age: {p.Age} Phone: {p.Phone} Disease: {p.Disease}");
    }
    else
    {
        Console.WriteLine("Patient not found");
    }
}

void EditPatient()
{
    Console.Write("Enter ID to edit: ");
    int id;

    try
    {
        id = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var p = patients.FirstOrDefault(x => x.Id == id);

    if (p != null)
    {
        Console.Write("New Name: ");
        p.Name = Console.ReadLine();

        Console.Write("New Cedula: ");
        p.Cedula = Console.ReadLine();

        Console.Write("New Age: ");
        p.Age = Console.ReadLine();

        Console.Write("New Phone: ");
        p.Phone = Console.ReadLine();

        Console.Write("New Disease: ");
        p.Disease = Console.ReadLine();

        Console.WriteLine("Patient updated!");
    }
    else
    {
        Console.WriteLine("Patient not found");
    }
}

void DeletePatient()
{
    Console.Write("Enter ID to delete: ");
    int id;

    try
    {
        id = Convert.ToInt32(Console.ReadLine());
    }
    catch
    {
        Console.WriteLine("Invalid ID!");
        return;
    }

    var p = patients.FirstOrDefault(x => x.Id == id);

    if (p != null)
    {
        patients.Remove(p);
        Console.WriteLine("Patient deleted!");
    }
    else
    {
        Console.WriteLine("Patient not found");
    }
}

class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Cedula { get; set; }
    public string Age { get; set; }
    public string Phone { get; set; }
    public string Disease { get; set; }

    public Patient(int id, string name, string cedula, string age, string phone, string disease)
    {
        Id = id;
        Name = name;
        Cedula = cedula;
        Age = age;
        Phone = phone;
        Disease = disease;
    }
}