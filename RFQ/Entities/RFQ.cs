using System;
namespace RFQ.Entities
{
    public class RFQEntity
    {
        public int Id { get; set; }
        public string RFQNumber { get; set;  }
        public string CustomerName 
        { get; set; }
        public string Description 
        { get; set; }
        public int Quantity { get; set; }
        public DateTime ReceivedDate 
        { get; set; }
        public DateTime ResponseDeadline
        { get; set; }
        public RFQStatus Status { get; set; }

    }
}
