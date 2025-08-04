using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment3.Question2
{
    // Generic repository for entity management
    public class Repository<T>
    {
        private List<T> items = new();

        public void Add(T item) => items.Add(item);

        public List<T> GetAll() => new(items);

        public T? GetById(Func<T, bool> predicate) =>
            items.FirstOrDefault(predicate);

        public bool Remove(Func<T, bool> predicate)
        {
            var item = items.FirstOrDefault(predicate);
            if (item != null)
            {
                items.Remove(item);
                return true;
            }
            return false;
        }
    }

    // Patient model
    public class Patient
    {
        public int Id;
        public string Name;
        public int Age;
        public string Gender;

        public Patient(int id, string name, int age, string gender)
        {
            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        public override string ToString() =>
            $"{Name} (ID: {Id}, Age: {Age}, Gender: {Gender})";
    }

    // Prescription model
    public class Prescription
    {
        public int Id;
        public int PatientId;
        public string MedicationName;
        public DateTime DateIssued;

        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id;
            PatientId = patientId;
            MedicationName = medicationName;
            DateIssued = dateIssued;
        }

        public override string ToString() =>
            $"Prescription ID: {Id}, Medication: {MedicationName}, Date: {DateIssued.ToShortDateString()}";
    }

    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new();
        private Repository<Prescription> _prescriptionRepo = new();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "John Doe", 30, "Male"));
            _patientRepo.Add(new Patient(2, "Jane Smith", 28, "Female"));
            _patientRepo.Add(new Patient(3, "Kwame Mensah", 35, "Male"));

            _prescriptionRepo.Add(new Prescription(1, 1, "Paracetamol", DateTime.Today));
            _prescriptionRepo.Add(new Prescription(2, 1, "Amoxicillin", DateTime.Today.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Ibuprofen", DateTime.Today));
            _prescriptionRepo.Add(new Prescription(4, 3, "Cough Syrup", DateTime.Today.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(5, 3, "Vitamin C", DateTime.Today));
        }

        public void BuildPrescriptionMap()
        {
            foreach (var prescription in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                    _prescriptionMap[prescription.PatientId] = new List<Prescription>();

                _prescriptionMap[prescription.PatientId].Add(prescription);
            }
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("All Registered Patients:");
            foreach (var patient in _patientRepo.GetAll())
            {
                Console.WriteLine(patient);
            }
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            if (_prescriptionMap.ContainsKey(id))
            {
                Console.WriteLine($"\nPrescriptions for Patient ID {id}:");
                foreach (var p in _prescriptionMap[id])
                {
                    Console.WriteLine(p);
                }
            }
            else
            {
                Console.WriteLine("No patient found with this ID.");
            }
        }
    }
}
