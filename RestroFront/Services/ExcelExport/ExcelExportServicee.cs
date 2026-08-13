using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using RestroFront.Interfaces;

namespace RestroFront.Helpers
{
    public class ExcelExportServicee : IExcelExportServicee
    {
        public byte[] Export<T>(IEnumerable<T> data, string sheetName, string reportTitle, string? subTitle = null)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add(SanitizeSheetName(sheetName));

            // Only export simple/scalar properties - skips nav properties, collections, etc.
            var props = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && IsSimpleType(p.PropertyType))
                .ToList();

            var colCount = Math.Max(props.Count, 1);

            // --- Title block ---
            var row = 1;
            ws.Cell(row, 1).Value = reportTitle;
            ws.Range(row, 1, row, colCount).Merge();
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;
            ws.Cell(row, 1).Style.Font.FontColor = XLColor.FromHtml("#0F3D3E");
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;

            if (!string.IsNullOrWhiteSpace(subTitle))
            {
                ws.Cell(row, 1).Value = subTitle;
                ws.Range(row, 1, row, colCount).Merge();
                ws.Cell(row, 1).Style.Font.Italic = true;
                ws.Cell(row, 1).Style.Font.FontColor = XLColor.FromHtml("#6B7280");
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                row++;
            }

            row++; // spacer row
            var headerRow = row;

            // --- Header row ---
            for (var i = 0; i < props.Count; i++)
            {
                var cell = ws.Cell(headerRow, i + 1);
                cell.Value = GetDisplayName(props[i]);
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F3D3E");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // --- Data rows ---
            var dataRow = headerRow + 1;
            var r = dataRow;
            foreach (var item in data)
            {
                for (var c = 0; c < props.Count; c++)
                {
                    var value = props[c].GetValue(item);
                    var cell = ws.Cell(r, c + 1);
                    SetCellValue(cell, value);
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    if (r % 2 == 0)
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFA");
                }
                r++;
            }

            if (r > dataRow)
            {
                ws.Range(headerRow, 1, r - 1, colCount).SetAutoFilter();
            }
            else
            {
                ws.Cell(dataRow, 1).Value = "No records found for the selected filters.";
                ws.Range(dataRow, 1, dataRow, colCount).Merge();
                ws.Cell(dataRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(dataRow, 1).Style.Font.Italic = true;
            }

            ws.SheetView.FreezeRows(headerRow);
            ws.Columns().AdjustToContents();
            // Guard against pathologically wide auto-fit columns
            foreach (var col in ws.ColumnsUsed())
                if (col.Width > 60) col.Width = 60;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static bool IsSimpleType(Type t)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t.IsPrimitive
                || t.IsEnum
                || t == typeof(string)
                || t == typeof(decimal)
                || t == typeof(DateTime)
                || t == typeof(DateOnly)
                || t == typeof(TimeOnly)
                || t == typeof(Guid);
        }

        private static string GetDisplayName(PropertyInfo p)
        {
            var attr = p.GetCustomAttribute<DisplayAttribute>();
            if (!string.IsNullOrWhiteSpace(attr?.Name)) return attr!.Name!;
            // "BillNo" -> "Bill No", "VATAmount" -> "VAT Amount"
            return Regex.Replace(p.Name, "(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", " ");
        }

        private static void SetCellValue(IXLCell cell, object? value)
        {
            switch (value)
            {
                case null:
                    cell.Value = string.Empty;
                    break;
                case DateTime dt:
                    cell.Value = dt;
                    cell.Style.DateFormat.Format = dt.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm";
                    break;
                case decimal or double or float:
                    cell.Value = Convert.ToDouble(value);
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;
                case int or long or short or byte:
                    cell.Value = Convert.ToInt64(value);
                    break;
                case bool b:
                    cell.Value = b ? "Yes" : "No";
                    break;
                default:
                    cell.Value = value.ToString();
                    break;
            }
        }

        private static string SanitizeSheetName(string name)
        {
            var invalid = new[] { '\\', '/', '*', '?', ':', '[', ']' };
            var clean = new string(name.Where(c => !invalid.Contains(c)).ToArray());
            if (string.IsNullOrWhiteSpace(clean)) clean = "Report";
            return clean.Length > 31 ? clean[..31] : clean;
        }
    }
}
