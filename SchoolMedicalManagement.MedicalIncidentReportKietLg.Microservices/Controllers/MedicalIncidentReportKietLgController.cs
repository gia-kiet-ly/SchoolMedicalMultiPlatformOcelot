using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolMedicalManagement.BusinessObject.Shared.Models.KietLG.Models;
using SchoolMedicalManagement.Common.Shared.KietLG;
using MedicalIncidentModel = SchoolMedicalManagement.BusinessObject.Shared.Models.KietLG.Models.MedicalIncidentReportKietLg;

namespace SchoolMedicalManagement.MedicalIncidentReportKietLg.Microservices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalIncidentReportKietLgController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IBus _bus;
        private List<MedicalIncidentModel> MedicalIncidentReportKietLgs;

        public MedicalIncidentReportKietLgController(ILogger<MedicalIncidentReportKietLgController> logger, IBus bus)
        {
            _logger = logger;
            _bus = bus;
            MedicalIncidentReportKietLgs = new List<MedicalIncidentModel>
            {
                new MedicalIncidentModel
                {
                    MedicalIncidentReportKietLgid = 1,
                    StudentName = "John Doe",
                    Description = "Polio",
                    SeverityLevel = 1,
                    IncidentDate = DateTime.Now,
                    CreatedDate = DateTime.Now,
                    IsHospitalized = false,
                    ReportedBy = "Dr. Smith",
                    DoctorInCharge = "Smith",
                    IncidentTypeKietLgid = 1
                },
                new MedicalIncidentModel
                {
                    MedicalIncidentReportKietLgid = 2,
                    StudentName = "Jane Doe",
                    Description = "Measles",
                    SeverityLevel = 1,
                    IncidentDate = DateTime.Now,
                    CreatedDate = DateTime.Now,
                    IsHospitalized = false,
                    ReportedBy = "Dr. Jones",
                    DoctorInCharge = "Jones",
                    IncidentTypeKietLgid = 2
                }
            };
        }

        // GET
        [HttpGet]
        public IEnumerable<MedicalIncidentModel> Get()
        {
            return MedicalIncidentReportKietLgs;
        }

        // GET
        [HttpGet("{id}")]
        public MedicalIncidentModel? Get(int id)
        {
            return MedicalIncidentReportKietLgs.Find(u => u.MedicalIncidentReportKietLgid == id);
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MedicalIncidentModel medical)
        {
            if (medical != null)
            {
                Uri uri = new Uri("rabbitmq://localhost/MedicalIncidentReportKietLgQueue");
                var endpoint = await _bus.GetSendEndpoint(uri);
                await endpoint.Send(medical);
                string messageLog = string.Format("[{0}] PUBLISH data to RabbitMQ.MedicalIncidentReportKietLgQueue: {1}", DateTime.Now, Ultilities.ConvertObjectToJSONString(medical));
                await Ultilities.WriteLoggerFileAsync(messageLog);
                _logger.LogInformation(messageLog);
                return Ok();
            }
            return BadRequest("Invalid data provided for MedicalIncidentReportKietLg.");

        }

        // PUT
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
