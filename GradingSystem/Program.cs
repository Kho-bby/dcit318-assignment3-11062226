using System;
using System.Collections.Generic;
using System.IO;
using SchoolGradingSystem;

namespace SchoolGradingRunner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string inputPath = "students.txt";   // Input file path
            string outputPath = "report.txt";    // Output file path

            EnsureSampleFileExists(inputPath);

            var processor = new StudentResultProcessor();

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputPath);
                processor.WriteReportToFile(students, outputPath);
                Console.WriteLine($"✅ Report successfully generated: {outputPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"❌ Error: Input file not found at {inputPath}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
                catch (SchoolGradingSystem.MissingFieldException ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Unexpected error: {ex.Message}");
            }
        }

       
        private static void EnsureSampleFileExists(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("📄 Sample input file not found. Creating students.txt with sample data...");
                File.WriteAllLines(filePath, new[]
                {
                    "101, Alice Smith, 84",
                    "102, Bob Jones, 67",
                    "103, Clara Johnson, 92",
                    "104, David Brown, 45"
                });
                Console.WriteLine("✅ Sample file created successfully.");
            }
        }
    }
}
