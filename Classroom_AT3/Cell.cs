using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classroom_AT3
{
    /// <summary>
    /// Cell class
    /// Purpose: Represents data and methods associated with a single cell
    ///          of a table-represented top-down view of a classroom 
    /// </summary>
    internal class Cell : IComparable<Cell>
    {
        public int ColumnNbr { get; set; }
        public int RowNbr { get; set; }
        public string CellValue { get; set; }
        public string FillCollor { get; set; }

        // constructor method
        public Cell(int columnNbr, int rowNbr, string cellValue, string fillCollor)
        {
            ColumnNbr = columnNbr;
            RowNbr = rowNbr;
            CellValue = cellValue;
            FillCollor = fillCollor;
        }


        /// <summary>
        /// Public implementation method: int CompareTo(Cell otherCellObj)
        /// Desciption: compare another Cell object's CellValue
        /// </summary>
        /// <param name="other"></param>
        /// <returns>
        /// Returns:
        /// 0 if both CelValue objects are the same
        /// -1 if CelValue is less than the CellValue in the other object
        /// 1 if CelValue is greater than the CelValue in the other object</returns>
        //CompareTo() Method
        //implemented from the IComparable interface
        public int CompareTo(Cell other)
        {
            return this.CellValue.CompareTo(other.CellValue);
        }

        public string ToPopUpDisplayString()
        {
            return CellValue + "\t\t" + RowNbr + "\t\t" + ColumnNbr;
        }

        /// <summary>
        /// Public override method: string ToString()
        /// Description: return CSV string value of cell object data (for saaving)
        /// </summary>
        /// <returns>string</returns>

        //ToString method overrides Object ToString() method
        public override string ToString()
        {
            return ColumnNbr.ToString() + "," + RowNbr.ToString() + "," + CellValue + "," + FillCollor;
        }

    }
}
