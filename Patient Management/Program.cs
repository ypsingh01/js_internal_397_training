using System;

// ====================== PATIENT (ABSTRACT BASE CLASS) ======================
abstract class Patient
{
    public int PatientId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public double BaseTreatmentCost { get; set; }

    public abstract double CalculateBill();
}

// ====================== DERIVED PATIENT TYPES ======================

class GeneralPatient : Patient
{
    public override double CalculateBill()
    {
        return BaseTreatmentCost;
    }
}

class EmergencyPatient : Patient
{
    public override double CalculateBill()
    {
        return BaseTreatmentCost + 2000;
    }
}

class InsurancePatient : Patient
{
    public override double CalculateBill()
    {
        return BaseTreatmentCost * 0.7;
    }
}

// ====================== BILLING DELEGATE ======================
delegate double BillingDelegate(Patient patient);

// ====================== BILLING MANAGER ======================
class BillingManager
{
    public double ApplyBilling(Patient patient, BillingDelegate billingLogic)
    {
        return billingLogic(patient);
    }
}

// ====================== EVENT NOTIFIER ======================
class HospitalNotifier
{
    public event Action<string> OnNotify;

    public void TriggerNotification(string message)
    {
        if (OnNotify != null)
        {
            OnNotify(message);
        }
    }
}

// ====================== DEPARTMENTS (EVENT SUBSCRIBERS) ======================

class AccountsDepartment
{
    public void ReceiveNotification(string message)
    {
        Console.WriteLine("Accounts Department Notified: " + message);
    }
}

class PharmacyDepartment
{
    public void ReceiveNotification(string message)
    {
        Console.WriteLine("Pharmacy Department Notified: " + message);
    }
}

class DoctorDepartment
{
    public void ReceiveNotification(string message)
    {
        Console.WriteLine("Doctor Department Notified: " + message);
    }
}

// ====================== MAIN PROGRAM ======================
class Program
{
    static void Main()
    {
        Console.WriteLine("===== Hospital Patient Management System =====\n");

        // Step 1: Admit Patient
        Console.Write("Enter Patient ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Patient Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter Base Treatment Cost: ");
        double cost = double.Parse(Console.ReadLine());

        // Step 2: Select Patient Type
        Console.WriteLine("\nSelect Patient Type:");
        Console.WriteLine("1. General Patient");
        Console.WriteLine("2. Emergency Patient");
        Console.WriteLine("3. Insurance Patient");

        int choice = int.Parse(Console.ReadLine());
        Patient patient;

        switch (choice)
        {
            case 1:
                patient = new GeneralPatient();
                break;
            case 2:
                patient = new EmergencyPatient();
                break;
            case 3:
                patient = new InsurancePatient();
                break;
            default:
                Console.WriteLine("Invalid choice!");
                return;
        }

        patient.PatientId = id;
        patient.Name = name;
        patient.Age = age;
        patient.BaseTreatmentCost = cost;

        // Step 3 & 4: Calculate Bill using Delegate
        BillingManager billingManager = new BillingManager();
        BillingDelegate billingStrategy = p => p.CalculateBill();

        double finalBill = billingManager.ApplyBilling(patient, billingStrategy);

        // Step 5: Generate Bill
        Console.WriteLine("\n===== BILL DETAILS =====");
        Console.WriteLine("Patient ID: " + patient.PatientId);
        Console.WriteLine("Name: " + patient.Name);
        Console.WriteLine("Age: " + patient.Age);
        Console.WriteLine("Final Bill Amount: ₹" + finalBill);

        // Step 6: Trigger Events & Notify Departments
        HospitalNotifier notifier = new HospitalNotifier();

        AccountsDepartment accounts = new AccountsDepartment();
        PharmacyDepartment pharmacy = new PharmacyDepartment();
        DoctorDepartment doctor = new DoctorDepartment();

        notifier.OnNotify += accounts.ReceiveNotification;
        notifier.OnNotify += pharmacy.ReceiveNotification;
        notifier.OnNotify += doctor.ReceiveNotification;

        notifier.TriggerNotification("Patient billing completed successfully.");

        Console.WriteLine("\nProcess completed. Press any key to exit.");
        Console.ReadKey();
    }
}
