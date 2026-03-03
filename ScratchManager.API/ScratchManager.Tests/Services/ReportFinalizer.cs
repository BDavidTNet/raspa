using FastReport;
using FastReport.Export.PdfSimple;
using ScratchManager.Tests.Services;
using System.Text.Json;

public class ReportFinalizer : IDisposable
{
    public void Dispose()
    {
        if (ReportsCollector.AllPassed && ReportsCollector.Reports.Any())
        {
            using Report report = new Report();

            // 1. Cargar la plantilla primero
            report.Load(@"C:\Users\Brayan.PACHON\Desktop\TestReport.frx");

            report.SetParameterValue("System", "ScratchManager.API");
            report.SetParameterValue("Environment", "Desarrollo");
            report.SetParameterValue("Ticket", "No aplica");
            report.SetParameterValue("Attempt", "1");
            report.SetParameterValue("Tester", "Brayan David Pachón Torres");
            report.SetParameterValue("Applicant", "Sosleny Paola Avila Bravo");

            // 2. Registrar tu lista como fuente de datos
            var data = ReportsCollector.Reports.Select(r => new TestCaseReport
            {
                TestName = r.TestName,
                Url = r.Url,
                HttpMethod = r.HttpMethod,
                Input = JsonSerializer.Serialize(r.Input, new JsonSerializerOptions { WriteIndented = true }),
                StatusCode = r.StatusCode,
                Output = JsonSerializer.Serialize(r.Output, new JsonSerializerOptions { WriteIndented = true }),
                AllAssertionsPassed = r.AllAssertionsPassed,
                Description = r.Description
            }).ToList();

            report.RegisterData(data, "TestCaseReport");


            //report.RegisterData(ReportsCollector.Reports, "TestCaseReport");
            report.GetDataSource("TestCaseReport").Enabled = true;

            // 3. Preparar el reporte
            report.Prepare();

            // 4. Exportar
            using PDFSimpleExport pdfExport = new PDFSimpleExport();
            string folder = @"C:\ReportesTest";
            string filePath = Path.Combine(folder, $"TestReport_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf");
            Directory.CreateDirectory(folder);
            report.Export(pdfExport, filePath);

        }
    }

}
