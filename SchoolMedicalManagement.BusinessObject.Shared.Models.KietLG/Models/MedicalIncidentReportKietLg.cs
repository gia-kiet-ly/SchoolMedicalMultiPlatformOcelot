using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SchoolMedicalManagement.BusinessObject.Shared.Models.KietLG.Models;

public partial class MedicalIncidentReportKietLg
{
    public int MedicalIncidentReportKietLgid { get; set; }

    [Required(ErrorMessage = "Ngày xảy ra sự cố là bắt buộc.")]
    [DataType(DataType.DateTime)]
    public DateTime? IncidentDate { get; set; }

    [Required(ErrorMessage = "Tên học sinh là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Tên học sinh không quá 100 ký tự.")]
    public string StudentName { get; set; }

    [Range(1, 5, ErrorMessage = "Mức độ nghiêm trọng phải từ 1 đến 5.")]
    public int? SeverityLevel { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [StringLength(100)]
    public string DoctorInCharge { get; set; }

    public bool? IsHospitalized { get; set; }

    [StringLength(100)]
    public string ReportedBy { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? CreatedDate { get; set; }

    public int? IncidentTypeKietLgid { get; set; }

    public virtual IncidentTypeKietLg IncidentTypeKietLg { get; set; }
}