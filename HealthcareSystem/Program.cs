using System;
using HealthcareSystem;

namespace HealthSystemRunner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new HealthSystemApp();

            // i. Seed Data
            app.SeedData();

            // ii. Build Prescription Map
            app.BuildPrescriptionMap();

            // iii. Print all patients
            app.PrintAllPatients();

            // iv. Select a patient and print prescriptions
            Console.Write("\nEnter a Patient ID to view prescriptions: ");
            if (int.TryParse(Console.ReadLine(), out int patientId))
            {
                app.PrintPrescriptionsForPatient(patientId);
            }
            else
            {
                Console.WriteLine("Invalid Patient ID.");
            }

            Console.WriteLine("\n=== End of Program ===");
        }
    }
}
