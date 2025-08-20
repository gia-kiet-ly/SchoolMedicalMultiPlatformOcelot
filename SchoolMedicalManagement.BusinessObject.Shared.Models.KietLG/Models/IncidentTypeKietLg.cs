using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SchoolMedicalManagement.BusinessObject.Shared.Models.KietLG.Models;

public partial class IncidentTypeKietLg
{
    public int IncidentTypeKietLgid { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public virtual ICollection<MedicalIncidentReportKietLg> MedicalIncidentReportKietLgs { get; set; } = new List<MedicalIncidentReportKietLg>();
}