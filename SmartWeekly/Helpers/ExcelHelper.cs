using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace SmartWeekly.Helpers
{
    public static class ExcelHelper
    {
        /// <summary>
        /// DataTable导出Excel
        /// </summary>
        /// <param name="dataTable">数据源</param>
        /// <param name="fileName">保存的文件名</param>
        /// <param name="sheetName">表名</param>
        public static void ExportToExcel(this DataTable dataTable, string fileName, string sheetName = "Sheet1")
        {
            ISheet sheet = null;
            IWorkbook workbook = null;
            try
            {
                if (dataTable == null || dataTable.Rows.Count == 0)
                    throw new Exception("无数据导出！");

                if (fileName.IndexOf(".xlsx") > 0) // 2007版本
                    workbook = new XSSFWorkbook();
                else if (fileName.IndexOf(".xls") > 0) // 2003版本
                    workbook = new HSSFWorkbook();
                else
                    throw new NotSupportedException("本机没有安装Excel，或安装的Excel版本过低！");

                if (string.IsNullOrEmpty(sheetName)) sheetName = "Sheet1";
                sheet = workbook.CreateSheet(sheetName);

                ICellStyle headerStyle = workbook.CreateCellStyle(); //首行填充黄色
                headerStyle.FillForegroundColor = IndexedColors.Yellow.Index;
                headerStyle.FillPattern = FillPattern.SolidForeground;

                // 每列列宽字典
                var dic = new Dictionary<int, int>();

                IRow row = sheet.CreateRow(0);
                for (int columnIndex = 0; columnIndex < dataTable.Columns.Count; columnIndex++)
                {
                    var cell = row.CreateCell(columnIndex);
                    cell.CellStyle = headerStyle;
                    cell.SetCellValue(dataTable.Columns[columnIndex].ColumnName); //设置列名

                    // 计算列宽
                    dic.Add(columnIndex, Encoding.Default.GetBytes(cell.StringCellValue).Length * 256 + 200);
                    int length = Encoding.Default.GetBytes(cell.StringCellValue).Length * 256 + 200;
                    length = length > 15000 ? 15000 : length;
                    // 若比已存在列宽更宽则替换，Excel限制最大宽度为15000
                    if (dic[columnIndex] < length)
                    {
                        dic[columnIndex] = length;
                    }
                }

                for (int rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
                {
                    row = sheet.CreateRow(rowIndex + 1);
                    for (int columnIndex = 0; columnIndex < dataTable.Columns.Count; columnIndex++)
                    {
                        row.CreateCell(columnIndex).SetCellValue(Convert.ToString(dataTable.Rows[rowIndex][columnIndex]));
                    }
                }

                for (int columnIndex = 0; columnIndex < dataTable.Columns.Count; columnIndex++)
                {
                    //sheet.AutoSizeColumn(columnIndex); //自适应宽度
                    sheet.SetColumnWidth(columnIndex, dic[columnIndex]); // 根据标题长度固定列宽
                }

                sheet.SetAutoFilter(new CellRangeAddress(0, 0, 0, dataTable.Columns.Count - 1)); //首行筛选
                sheet.CreateFreezePane(dataTable.Columns.Count, 1); //首行冻结
                using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    workbook.Write(fs); //写入到excel
                }
            }
            finally
            {
                if (workbook != null)
                    workbook.Close();
            }
        }
    }
}
