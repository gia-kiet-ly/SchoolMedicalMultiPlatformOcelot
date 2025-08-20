using MassTransit;
using SchoolMedicalManagement.BusinessObject.Shared.Models.KietLG.Models;
using SchoolMedicalManagement.Common.Shared.KietLG;

namespace SchoolMedicalManagement.IncidentTypeKietLg.Microservices.Consumers
{
    public class MedicalIncidentReportKietLgConsumer : IConsumer<MedicalIncidentReportKietLg>
    {
        private readonly ILogger<MedicalIncidentReportKietLgConsumer> _logger;
        public MedicalIncidentReportKietLgConsumer(ILogger<MedicalIncidentReportKietLgConsumer> logger)
        {
            _logger = logger;
        }
        public async Task Consume(ConsumeContext<MedicalIncidentReportKietLg> context)
        {
            var medical = context.Message;
            if (medical != null)
            {
                string messageLog = string.Format("[{0}] CONSUME data from RabbitMQ.MedicalIncidentReportKietLgQueue: {1}", DateTime.Now, Ultilities.ConvertObjectToJSONString(medical));
                Ultilities.ConvertObjectToJSONString(medical);
                await Ultilities.WriteLoggerFileAsync(messageLog);
                _logger.LogInformation("Received MedicalIncidentReportKietLg: {MedicalIncidentReportKietLg}", medical);
            }
        }
    }
}
