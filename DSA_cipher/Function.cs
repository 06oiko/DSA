using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Reflection;
using System.Diagnostics.Contracts;

namespace ADFGVX_cipher
{

    internal static class Function
    {
        public static DataTable ConvertArrayToDataTable(char[,] array)
        {
            DataTable table = new DataTable();

            for (int i = 0; i < array.GetLength(1); i++)
            {
                table.Columns.Add($"Column {i + 1}");
            }

            for (int i = 0; i < array.GetLength(0); i++)
            {
                DataRow row = table.NewRow();
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    row[j] = array[i, j];
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public static void InitialAplphabet(List<char> alphabet)
        {
            alphabet.Clear();

            switch (mode)
            {
                case Mode.ADFGVX: 
                    for (int i = 0; i < 36; i++)
                    {
                        if (i < 26) alphabet.Add((char)('A' + i));
                        else alphabet.Add(Convert.ToChar((i - 26).ToString()));
                    }
                    break;
                case Mode.ADFGX:
                    for (int i = 0; i < 26; i++)
                    {
                        char letter = (char)('A' + i);
                        if (language == Language.English && letter != engReplace[0]) alphabet.Add(letter);
                        else if (language == Language.Czech && letter != czReplace[0]) alphabet.Add(letter);
                    }
                    break;
                case Mode.NONE:
                    throw new NotImplementedException("Mode = NONE(Alphabet_init)");
                    //break;
            }
        }

        public static string InitRandomAlphabet()
        {
            List<int> indexList = new List<int>();

            switch (mode)
            {
                case Mode.ADFGVX:
                    for (int i = 0; i < 36; i++)
                    {
                        if (i < 26) indexList.Add((int)('A' + i));
                        else indexList.Add(i - 26 + (int)'0');
                    }
                    break;
                case Mode.ADFGX:
                    for (int i = 0; i < 26; i++)
                    {
                        char letter = (char)('A' + i);
                        if (language == Language.English && letter != engReplace[0]) indexList.Add((int)letter);
                        else if (language == Language.Czech && letter != czReplace[0]) indexList.Add((int)letter);
                    }
                    break;
                case Mode.NONE:
                    throw new NotImplementedException("Mode = NONE(Alphabet_init)");
            }

            Random random = new Random();
            StringBuilder result = new StringBuilder();

            for (int i = indexList.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int temp = indexList[i];
                indexList[i] = indexList[j];
                indexList[j] = temp;
            }

            foreach (int index in indexList)
            {
                result.Append((char)index);
            }

            return result.ToString();
        }

        public static void InitialDataGrid(string keyword, DataGridView matrix, char[,] cipherMatrix, List<char> alphabet)
        {
            int lengthKeyword = keyword.Length;
            int letterPointer = 0;
            string ADFGVX_str = "ADFGVX";
            string ADFGX_str = "ADFGX";

            switch (mode)
            {
                case Mode.ADFGVX:
                    for (int i = 0;;)
                    {
                        for (int k = 1; k < cipherMatrix.GetLength(1); k++)
                        {
                            cipherMatrix[i, k] = ADFGVX_str[letterPointer];
                            cipherMatrix[k, i] = ADFGVX_str[letterPointer];
                            letterPointer++;
                        }
                        letterPointer = 0;
                        break;
                    }
                break;
                case Mode.ADFGX:
                    for (int i = 0; ;)
                    {
                        for (int k = 1; k < cipherMatrix.GetLength(1); k++)
                        {
                            cipherMatrix[i, k] = ADFGX_str[letterPointer];
                            cipherMatrix[k, i] = ADFGX_str[letterPointer];
                            letterPointer++;
                        }
                        letterPointer = 0;
                        break;
                    }
                    break;
                case Mode.NONE:
                    throw new NotImplementedException("Mode = NONE(InitialDataGrid)");
                    //break;
            }


            for (int j = 1; j < cipherMatrix.GetLength(0); j++)
            {
                for (int k = 1; k < cipherMatrix.GetLength(1); k++)
                {
                    if (lengthKeyword > letterPointer)
                    {
                        alphabet.Remove(keyword[letterPointer]);
                        cipherMatrix[j, k] = keyword[letterPointer];
                        letterPointer++;
                    }
                    else
                    {
                        char insertElemet = alphabet.First();
                        cipherMatrix[j, k] = insertElemet;
                        alphabet.Remove(insertElemet);
                    }
                }
            }

            matrix.DataSource = ConvertArrayToDataTable(cipherMatrix);
            matrix.Rows[0].DefaultCellStyle.ForeColor = Color.Red;
            matrix.Columns[0].DefaultCellStyle.ForeColor = Color.Red;
        }

        public static bool CheckColumnKey(string keyword, List<char> alphabet)
        {
            bool flag = false;
            keyword = keyword.Replace(" ", "");

            if (keyword == "")
            {
                MessageBox.Show("Please print a column key.");
                return false;
            }

            foreach (char letter in keyword)
            {
                for (int i = 0; i < alphabet.Count; i++)
                {
                    if (letter == alphabet[i])
                    {
                        flag = true;
                        break;
                    }
                }

                if (flag == false)
                {
                    MessageBox.Show("Please, use only English letters and numbers.", "Warning");
                    return false;
                }
                else flag = false;
            }
            return true;
        }

        public static bool CheckKeyword(string keyword, List <char> alphabet)
        {
            bool flag = false;
            keyword = keyword.Replace(" ", "");

            foreach (char letter in keyword)
            {
                for (int i = 0; i < alphabet.Count; i++)
                {
                    if (letter == alphabet[i])
                    {
                        flag = true;
                        break;
                    }
                }

                if (flag == false)
                {
                    MessageBox.Show("Please, use only English letters and numbers.", "Warning");
                    return false;
                }
                else flag = false;
            }

            for (int j = 0; j < keyword.Length; j++)
            {
                for (int k = 0; k < keyword.Length && !(j == k); k++)
                {
                    if (keyword[j] == keyword[k])
                    {

                        MessageBox.Show("Please, use only unical letters.", "Error");

                        return false;
                    }
                }
            }
            return true;
        }

        public static int[] FindCords(char letter, char[,] cipherMatrix, int start, bool columnRow)
        {
            int[] coords = new int[2];

            if(columnRow == false) goto column;

            for (int j = start; j < cipherMatrix.GetLength(0); j++)
            {
                for (int k = start; k < cipherMatrix.GetLength(1); k++)
                {
                    if (cipherMatrix[j, k] == letter)
                    {
                        coords[0] = j; coords[1] = k;
                        return coords;
                    }
                }
            }

            column:

            for (int j = start; j < cipherMatrix.GetLength(1); j++)
            {
                for (int k = start; k < cipherMatrix.GetLength(0); k++)
                {
                    if (cipherMatrix[k, j] == letter)
                    {
                        coords[0] = k; coords[1] = j;
                        return coords;
                    }
                }
            }
            return null;
        }

        public static string Substitution(string openText, char[,] polybiusSquare)
        {
            string result = "";

            foreach (char letter in openText)
            {
                int[] coords = FindCords(letter, polybiusSquare, 1, true);
                if (coords == null) throw new NotImplementedException("Ещё не готово.");

                result += polybiusSquare[coords[0], 0].ToString() + polybiusSquare[0, coords[1]].ToString();
            }

            return result;
        }

        public static string deSubstitution(string reTransText, char[,] polybiusSquare)
        {
            string result = "";
            reTransText = reTransText.Replace(" ", "");

            for(int i = 1; i < reTransText.Length; i+=2)
            {
                int[] coords1 = FindCords(reTransText[i-1], polybiusSquare, 0, false);
                int[] coords2 = FindCords(reTransText[i], polybiusSquare, 0, true);
                if (coords1 == null || coords2 == null) MessageBox.Show("Unexpected symbol in cipher text.");

                result += polybiusSquare[coords1[0], coords2[1]];
            }

            return result;
        }

        public static string Transposition(string substText, string columnKey)
        {
            int height = 0;
            int letterPointer = 0;
            List<int> transCoords = new List<int>();
            char[] columnKeyArr = columnKey.ToCharArray();
            Array.Sort(columnKeyArr);

            if (substText.Length % columnKey.Length > 0) height = (substText.Length / columnKey.Length) + 2;
            else height = (substText.Length / columnKey.Length) + 1;

            char[,] transMatrix = new char[height, columnKey.Length];

            for(int i = 0; i < columnKey.Length; i++) transMatrix[0, i] += columnKey[i];

            for(int i = 1; i < transMatrix.GetLength(0); i++)
            {
                for (int k = 0; k < transMatrix.GetLength(1); k++)
                {
                    if (letterPointer < substText.Length)
                    {
                        transMatrix[i, k] = substText[letterPointer];
                        letterPointer++;
                    }
                    else break;
                }
            }

            string sorted = "";

            for (int i = 0; i < columnKeyArr.Length; i++) sorted += columnKeyArr[i];

            transCoords = GetSortedIndices(columnKey, sorted);

            transMatrix = ReorderColumns(transMatrix, transCoords);

            return TwoDimensionalArrayToStringOrdColumns(transMatrix);
        }

        public static List<int> GetSortedIndices(string original, string sorted)
        {
            List<int> indices = new List<int>();
            StringBuilder colSort = new StringBuilder(original);

            while (sorted.Length > 0)
            {
                int indexDel = colSort.ToString().IndexOf(sorted[0]);
                indices.Add(indexDel);

                sorted = sorted.Remove(0, 1);
                colSort[indexDel] = ' ';
            }

            return indices;
        }

        public static string deTransposition(string cipherText, string columnKey)
        {
            int height = 0;
            int letterPointer = 0;
            List<int> transCoords = new List<int>();

            if (cipherText.Length % columnKey.Length > 0) height = (cipherText.Length / columnKey.Length) + 2;
            else height = (cipherText.Length / columnKey.Length) + 1;

            char[,] transMatrix = new char[height, columnKey.Length];

            char[] columnKeyArr = columnKey.ToCharArray();

            Array.Sort(columnKeyArr);

            for (int i = 0; i < columnKey.Length; i++) transMatrix[0, i] += columnKeyArr[i];

            for (int col = 0; col < transMatrix.GetLength(1); col++)
            {
                for (int row = 1; row < transMatrix.GetLength(0); row++)
                {
                    if (letterPointer < cipherText.Length)
                    {
                        transMatrix[row, col] = cipherText[letterPointer];
                        letterPointer++;
                    }
                }
            }

            string original = "";

            for(int i = 0; i < columnKeyArr.Length; i++) original += columnKeyArr[i];
            
            StringBuilder colSort = new StringBuilder(original);

            while(true)
            {
                if (columnKey.Length == 0) break;

                int indexDel = colSort.ToString().IndexOf(columnKey[0]);

                transCoords.Add(indexDel);
                columnKey = columnKey.Remove(0, 1);
                colSort[indexDel] = ' ';
            }

            transMatrix = ReorderColumns(transMatrix, transCoords);

            return TwoDimensionalArrayToStringOrdRows(transMatrix);
        }

        static string TwoDimensionalArrayToStringOrdRows(char[,] TwoDimArray)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 1; i < TwoDimArray.GetLength(0); i++)
            {
                for (int k = 0; k < TwoDimArray.GetLength(1); k++)
                {
                    if (TwoDimArray[i, k] != '\0')
                    {
                        result.Append(TwoDimArray[i, k]);
                    }
                    else
                    {
                        result.Append('Q');
                    }
                }
            }
            return result.ToString();
        }

        static string TwoDimensionalArrayToStringOrdColumns(char[,] TwoDimArray)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < TwoDimArray.GetLength(1); i++)
            {
                for (int k = 1; k < TwoDimArray.GetLength(0); k++)
                {
                    if (TwoDimArray[k, i] != '\0')
                    {
                        result.Append(TwoDimArray[k, i]);
                    }
                    //else if(TwoDimArray[k, i] != 'Q')
                    //{
                    //   continue;
                    //}
                    else
                    {
                        result.Append('Q');
                    }
                }
            }
            return result.ToString();
        }

        static char[,] ReorderColumns(char[,] matrix, List<int> columnOrder)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            char[,] reorderedMatrix = new char[rows, cols];

            for (int i = 0; i < columnOrder.Count; i++)
            {
                int sourceColumn = columnOrder[i];
                for (int j = 0; j < rows; j++)
                {
                    reorderedMatrix[j, i] = matrix[j, sourceColumn];
                }
            }

            return reorderedMatrix;
        }

        static string RemoveDiacritics(string text)
        {
            string normalizedString = text.Normalize(NormalizationForm.FormD);
            string result = "";

            foreach (char c in normalizedString)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    result += c;
                }
            }

            return result.Normalize(NormalizationForm.FormC);
        }

        public static string FilterText(string text, Language lang, Mode mode)
        {
            string result = "";

            switch (mode)
            {
                case Mode.ADFGVX:
                    string res = "";

                    string withoutDiacritics = RemoveDiacritics(text);
                    withoutDiacritics = withoutDiacritics.ToUpper();

                    foreach (char c in withoutDiacritics)
                    {
                        if (changeFilterADFGVX.TryGetValue(c, out string replacedText))
                        {
                            res += replacedText;
                        }
                        else
                            res += c;
                    }

                    text = res;

                    string pattern = @"[^A-Z1-9]";

                    result = Regex.Replace(res, pattern, "");

                    return result;
                case Mode.ADFGX:
                    char smbForReplace;
                    char smbToReplace;

                    if (lang == Language.Czech)
                    {
                        smbForReplace = czReplace[0];
                        smbToReplace = czReplace[1];
                    }
                    else
                    {
                        smbForReplace = engReplace[0];
                        smbToReplace = engReplace[1];
                    }

                    string withoutDiacritic = RemoveDiacritics(text);
                    withoutDiacritic = withoutDiacritic.ToUpper();

                    foreach (char c in withoutDiacritic)
                    {
                        if (changeFilterADFGX.TryGetValue(c, out string replacedText))
                        {
                            result += replacedText;
                        }
                        else
                            result += c;
                    }

                    text = result;
                    result = "";

                    for (int i = 0; i < text.Length; i++)
                    {
                        if (text[i] == smbForReplace) result += smbToReplace;
                        else result += text[i];
                    }

                    string patter = @"[^A-Z]";

                    result = Regex.Replace(result, patter, "");

                    return result;
            }

            return result;
        }

        public static string DivideString(string text, int shift)
        {
            string result = "";
            int i = 0;

            foreach (char symbol in text)
            {
                if (i == shift)
                {
                    result += " ";
                    i = 0;
                }

                result += symbol;
                i++;
            }

            return result;
        }
    }
}
