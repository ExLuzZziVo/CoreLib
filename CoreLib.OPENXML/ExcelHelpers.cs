#region

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CoreLib.CORE.Helpers.StringHelpers;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Spreadsheet;

#endregion

namespace CoreLib.OPENXML
{
    public static class ExcelHelpers
    {
        private const string IgnoreAutoSizing = nameof(IgnoreAutoSizing);
        private const int MaxExcelColumnNumber = 16384;

        /// <summary>
        /// Gets all cells from the specified row
        /// </summary>
        /// <param name="row">Target row</param>
        /// <returns>A sequence of cells in a specified row</returns>
        /// <exception cref="ArgumentNullException"><paramref name="row"/> is null</exception>
        /// <exception cref="ArgumentException">Cells must be ordered by column reference</exception>
        public static IEnumerable<Cell> GetRowCells(this Row row)
        {
            if (row == null)
            {
                throw new ArgumentNullException(nameof(row));
            }

            var nextColumnIndex = 0;

            foreach (var cell in row.Descendants<Cell>())
            {
                var currentColumnIndex = GetColumnIndex(cell.CellReference);

                if (currentColumnIndex < nextColumnIndex)
                {
                    throw new ArgumentException("Cells must be ordered by column reference.", nameof(row));
                }

                for (; nextColumnIndex < currentColumnIndex; nextColumnIndex++)
                {
                    yield return new Cell();
                }

                yield return cell;

                nextColumnIndex = currentColumnIndex + 1;
            }
        }

        /// <summary>
        /// Gets the zero-based column index from a cell reference
        /// </summary>
        /// <param name="cellReference">Cell reference</param>
        /// <returns>Zero-based column index</returns>
        /// <exception cref="FormatException">The format of <paramref name="cellReference"/> is invalid</exception>
        /// <exception cref="ArgumentOutOfRangeException">Cell reference column is outside the Excel worksheet limits</exception>
        private static int GetColumnIndex(string cellReference)
        {
            if (string.IsNullOrEmpty(cellReference))
            {
                throw new FormatException("Cell reference must contain a column and row.");
            }

            var columnIndex = 0;
            var currentPosition = 0;

            while (currentPosition < cellReference.Length)
            {
                var character = char.ToUpperInvariant(cellReference[currentPosition]);

                if (character is < 'A' or > 'Z')
                {
                    break;
                }

                var digit = character - 'A' + 1;

                columnIndex = columnIndex * 26 + digit;

                if (columnIndex > MaxExcelColumnNumber)
                {
                    throw new ArgumentOutOfRangeException(nameof(cellReference),
                        "Cell reference column is outside the Excel worksheet limits.");
                }

                currentPosition++;
            }

            if (currentPosition == 0)
            {
                throw new FormatException("Cell reference doesn't contain a column name.");
            }

            return columnIndex - 1;
        }

        /// <summary>
        /// Creates new <see cref="Cell"/>
        /// </summary>
        /// <param name="value">Cell value</param>
        /// <param name="dataType">Value data type</param>
        /// <param name="styleIndex">Cell style index. Default value: 0</param>
        /// <returns>New <see cref="Cell"/></returns>
        public static Cell ConstructCell(string value, CellValues dataType, uint styleIndex = 0)
        {
            return new Cell
            {
                CellValue = new CellValue(value),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = styleIndex
            };
        }

        /// <summary>
        /// Tries to automatically resize columns on a sheet
        /// </summary>
        /// <param name="sheetData">Sheet to resize</param>
        /// <param name="sharedStringTable">Shared string table used by the sheet, if any</param>
        /// <returns>Resized columns</returns>
        /// <exception cref="ArgumentNullException"><paramref name="sheetData"/> is null</exception>
        public static Columns AutoSize(SheetData sheetData, SharedStringTable sharedStringTable = null)
        {
            if (sheetData == null)
            {
                throw new ArgumentNullException(nameof(sheetData));
            }

            var maxColWidth = GetMaxCharacterWidth(sheetData, sharedStringTable);
            var columns = new Columns();
            const double maxWidth = 8D;

            foreach (var item in maxColWidth)
            {
                var width = Math.Truncate(((item.Value + 4) * maxWidth + 5) / maxWidth * 256) / 256;
                var pixels = Math.Truncate((256 * width + Math.Truncate(128 / maxWidth)) / 256 * maxWidth);
                var characterWidth = Math.Truncate((pixels - 5) / maxWidth * 100 + 0.5) / 100;

                var col = new Column
                {
                    BestFit = true,
                    Min = (uint)(item.Key + 1),
                    Max = (uint)(item.Key + 1),
                    CustomWidth = true,
                    Width = characterWidth
                };

                columns.Append(col);
            }

            return columns;
        }

        /// <summary>
        /// Calculates the maximum text size of a cell in each row
        /// </summary>
        /// <param name="sheetData">A sheet to get column sizes</param>
        /// <param name="sharedStringTable">Shared string table used by the sheet, if any</param>
        /// <returns>A dictionary where the key is the column index and the value is the calculated text size</returns>
        private static Dictionary<int, int> GetMaxCharacterWidth(OpenXmlElement sheetData,
            SharedStringTable sharedStringTable)
        {
            var maxColWidth = new Dictionary<int, int>();
            var rows = sheetData.Elements<Row>();
            uint[] numberStyles = []; //styles that will add extra chars
            uint[] boldStyles = [1]; //styles that will bold

            foreach (var r in rows)
            {
                var cells = r.Elements<Cell>().ToArray();

                for (var i = 0; i < cells.Length; i++)
                {
                    var cell = cells[i];
                    var cellTextLength = 0;

                    var isAutoSizingIgnored = cell.ExtendedAttributes.Any(a =>
                        a.LocalName == IgnoreAutoSizing &&
                        a.NamespaceUri == nameof(CoreLib));

                    if (isAutoSizingIgnored)
                    {
                        cell.RemoveAttribute(nameof(IgnoreAutoSizing), nameof(CoreLib));
                    }
                    else
                    {
                        var cellValue = cell.DataType != null && cell.DataType == CellValues.SharedString &&
                                        sharedStringTable != null
                            ? cell.GetCellValue(sharedStringTable)
                            : cell.CellValue == null
                                ? cell.FirstChild is InlineString str ? str.Text?.Text ?? string.Empty : string.Empty
                                : cell.CellValue.InnerText;

                        cellTextLength = cellValue.Length;

                        if (cellTextLength > 0)
                        {
                            if (cell.StyleIndex != null && ((IList)numberStyles).Contains(cell.StyleIndex))
                            {
                                var thousandCount = (int)Math.Truncate((double)cellTextLength / 4);
                                cellTextLength += 3 + thousandCount;
                            }

                            if (cell.StyleIndex != null && ((IList)boldStyles).Contains(cell.StyleIndex))
                            {
                                cellTextLength += 1;
                            }

                            cellTextLength -= (int)Math.Round(
                                cellValue.Count(ch => char.IsPunctuation(ch) || char.IsWhiteSpace(ch)) * 0.4, 0,
                                MidpointRounding.AwayFromZero);

                            cellTextLength += (int)Math.Round(cellValue.UppercaseCharactersCount() * 0.4, 0,
                                MidpointRounding.AwayFromZero);
                        }
                    }

                    if (maxColWidth.TryGetValue(i, out var current))
                    {
                        if (cellTextLength > current)
                        {
                            maxColWidth[i] = cellTextLength;
                        }
                    }
                    else
                    {
                        maxColWidth.Add(i, cellTextLength);
                    }
                }
            }

            return maxColWidth;
        }

        /// <summary>
        /// Creates a default stylesheet for a spreadsheet
        /// </summary>
        /// <returns>New stylesheet with following parameters:
        /// 1. Fonts:
        ///     1) Font size: 12, Font name: Times New Roman
        ///     2) Font size: 12, Font name: Times New Roman, Font color: White, Font weight: Bold
        /// 2. Fills:
        ///     1) No fill
        ///     2) #7D7D7D
        ///     3) #666666
        /// 3. Borders:
        ///     1) No borders
        ///     2) Thin black borders
        /// 4. Cell formats:
        ///     1) Default
        ///     2) Font: 1, Fill: 1, Borders: 2, Alignment: <see cref="HorizontalAlignmentValues.Left"/>-<see cref="VerticalAlignmentValues.Center"/>
        ///     3) Font: 2, Fill: 3, Borders: 2, Alignment: <see cref="HorizontalAlignmentValues.Left"/>-<see cref="VerticalAlignmentValues.Center"/>
        ///     4) Font: 1, Fill: 1, Borders: 1, Alignment: <see cref="HorizontalAlignmentValues.Center"/>-<see cref="VerticalAlignmentValues.Center"/>
        ///     5) Font: 1, Fill: 1, Borders: 2, Alignment: <see cref="HorizontalAlignmentValues.Center"/>-<see cref="VerticalAlignmentValues.Center"/>
        ///     6) Font: 1, Fill: 1, Borders: 2, Alignment: <see cref="HorizontalAlignmentValues.Left"/>-<see cref="VerticalAlignmentValues.Center"/>
        /// </returns>
        public static Stylesheet GenerateStylesheet()
        {
            var fonts = new Fonts(
                new Font(
                    new FontSize { Val = 12 },
                    new FontName { Val = "Times New Roman" }
                ),
                new Font(
                    new FontSize { Val = 12 },
                    new Bold(),
                    new Color { Rgb = "FFFFFF" },
                    new FontName { Val = "Times New Roman" }
                ));

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = new HexBinaryValue { Value = "66666666" } })
                    { PatternType = PatternValues.Solid })
            );

            var borders = new Borders(
                new Border(),
                new Border(
                    new LeftBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder())
            );

            var cellFormats = new CellFormats(
                new CellFormat(),
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    Alignment = new Alignment
                    {
                        Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center,
                        Indent = 1
                    },
                    ApplyAlignment = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyFont = true
                },
                new CellFormat
                {
                    FontId = 1,
                    FillId = 2,
                    BorderId = 1,
                    Alignment = new Alignment
                    {
                        Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center,
                        Indent = 1
                    },
                    ApplyAlignment = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyFont = true
                },
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 0,
                    Alignment = new Alignment
                        { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyAlignment = true,
                    ApplyFont = true
                },
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    Alignment = new Alignment
                        { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyAlignment = true,
                    ApplyFont = true
                },
                new CellFormat
                {
                    FontId = 0,
                    FillId = 0,
                    BorderId = 1,
                    Alignment = new Alignment
                    {
                        Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center,
                        Indent = 1
                    },
                    ApplyFill = true,
                    ApplyBorder = true,
                    ApplyAlignment = true,
                    ApplyFont = true
                }
            );

            var styleSheet = new Stylesheet(fonts, fills, borders, cellFormats);

            return styleSheet;
        }

        /// <summary>
        /// Gets the value of the specified cell
        /// </summary>
        /// <param name="cell">Target cell</param>
        /// <param name="sst">Table of string values of cells</param>
        /// <returns>The string value of the specified cell</returns>
        /// <exception cref="ArgumentNullException"><paramref name="cell"/> or <paramref name="sst"/> is null</exception>
        public static string GetCellValue(this Cell cell, SharedStringTable sst)
        {
            if (cell == null)
            {
                throw new ArgumentNullException(nameof(cell));
            }

            if (sst == null)
            {
                throw new ArgumentNullException(nameof(sst));
            }

            if (cell.DataType != null && cell.DataType == CellValues.SharedString)
            {
                if (cell.CellValue == null ||
                    !int.TryParse(cell.CellValue.Text, out var ssid) ||
                    ssid < 0 || ssid >= sst.ChildElements.Count)
                {
                    return string.Empty;
                }

                return sst.ChildElements[ssid].InnerText.TrimWholeString();
            }

            return cell.CellValue != null ? cell.CellValue.Text.TrimWholeString() : string.Empty;
        }

        /// <summary>
        /// Gets the name of a column by its index
        /// </summary>
        /// <param name="columnIndex">Column index</param>
        /// <returns>The name of the column</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="columnIndex"/> is less than 0</exception>
        public static string GetCellColumnName(int columnIndex)
        {
            if (columnIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(columnIndex), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanOrEqualError,
                    nameof(columnIndex), 0));
            }

            var dividend = columnIndex + 1;
            var columnName = string.Empty;

            while (dividend > 0)
            {
                var modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }

            return columnName;
        }

        /// <summary>
        /// Gets an <see cref="OpenXmlAttribute"/> attribute that can be attached to a <see cref="Cell"/> to ignore its automatic resizing by the <see cref="AutoSize"/> method
        /// </summary>
        /// <returns>The <see cref="OpenXmlAttribute"/> to ignore resizing by the <see cref="AutoSize"/> method</returns>
        public static OpenXmlAttribute GetIgnoreAutoSizingAttribute()
        {
            return new OpenXmlAttribute(IgnoreAutoSizing, nameof(CoreLib), null);
        }
    }
}
