using OfficeOpenXml;
using ExpenseTracker.Core.Models;
using ExpenseTracker.Core.Entities;
using ExpenseTracker.Core.Interfaces.Services;

public class ReportService : IReportService
{
    public async Task<byte[]> GenerateChartReportExcelAsync(ChartData chartData)
    {
        ExcelPackage.License.SetNonCommercialPersonal("Mateusz Rączka");

        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Raport");

        sheet.Cells["A1"].Value = $"Finanse report ({chartData.PeriodType})";
        sheet.Cells["A1"].Style.Font.Bold = true;

        sheet.Cells["A3"].Value = "PeriodType";
        sheet.Cells["B3"].Value = "Date/Period";
        sheet.Cells["C3"].Value = "TotalIncome";
        sheet.Cells["D3"].Value = "TotalExpenses";
        sheet.Cells["A3:D3"].Style.Font.Bold = true;

        int row = 4;

        foreach (var column in chartData.Data)
        {
            sheet.Cells[row, 1].Value = chartData.PeriodType.ToString();
            sheet.Cells[row, 2].Value = column.Column;
            sheet.Cells[row, 3].Value = (double)column.TotalIncomes;
            sheet.Cells[row, 4].Value = (double)column.TotalExpenses;
            row++;
        }

        sheet.Cells[$"A3:D{row - 1}"].AutoFitColumns();

        return await package.GetAsByteArrayAsync();
    }
}
