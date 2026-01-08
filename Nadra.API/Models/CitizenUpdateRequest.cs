using System.ComponentModel.DataAnnotations;

namespace Nadra.API.Models
{
    public class CitizenUpdateRequest
    {
        [Key]
        public int RequestId { get; set; }
        public int CitizenId { get; set; }
        public int RequestedByDepartmentId { get; set; }
        public string RequestedField { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Status { get; set; }
        public DateTime RequestedDate { get; set; }
    }
}
