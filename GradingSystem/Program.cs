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
            // Input file path
            string inputPath = "students.txt";  
            // Output file path 
            string outputPath = "report.txt";    

            var processor = new StudentResultProcessor();

            try
            {
                List<Student> students = processor.ReadStudentsFromFile(inputPath);
                processor.WriteReportToFile(students, outputPath);
                Console.WriteLine($"Report successfully generated: {outputPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: Input file not found at {inputPath}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (SchoolGradingSystem.MissingFieldException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
