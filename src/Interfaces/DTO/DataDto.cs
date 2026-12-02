using System;

namespace Interfaces.DTO
{
    // dto для отчетов как данных
    public class DataDto
    {
        public string? Name { get; set; }
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
    }
}
