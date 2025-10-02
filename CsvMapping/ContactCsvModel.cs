using CsvHelper.Configuration;
using System;


namespace TestTaskForBits.CsvMapping
{
    public class ContactCsvModel
    {
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool Married { get; set; }
        public string Phone { get; set; }
        public decimal Salary { get; set; }
    }


    public sealed class ContactCsvMap : ClassMap<ContactCsvModel>
    {
        public ContactCsvMap()
        {
            Map(m => m.Name).Name("Name");
            Map(m => m.DateOfBirth).Name("Date of birth").TypeConverterOption.Format("yyyy-MM-dd");
            Map(m => m.Married).Name("Married");
            Map(m => m.Phone).Name("Phone");
            Map(m => m.Salary).Name("Salary");
        }
    }
}