using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using OfficeOpenXml.Table;
using DG.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace DG.Web.Models
{
    public class ExcelExportModel
    {
        public ExcelExportModel()
        {

        }

        public string GetCellIndex(int colNumber, int rowNumber)
        {
            return ((char)(64 + colNumber)).ToString() + rowNumber.ToString();
        }

        public string GetCellRange(int startColNumber, int startRowNumber, int endColNumber, int endRowNumber)
        {
            return ((char)(64 + startColNumber)).ToString() + startRowNumber.ToString() + ":" + ((char)(64 + endColNumber)).ToString() + endRowNumber.ToString();
        }

    }
}
