/*
    Filename:   Form1.cs
    Purpose:    1. Set up GUI components for running application
                2. Set up customisation for Data Grid View (table object)
                3. Initialise private data - cellList and studentList
                4. Initialise private data - currentFilePath and sortStatus
    Author:     Marina Bombini
    Date:       03/06/2025
    Version:    1.0
    Notes:      Potential Issues:
	

    Development Plan:
    [DONE]            1. Create GUI components                                                                
    [DONE]            2. Create Cell class (data for students, desks mapping for class)                       
    [DONE]            3. Set up Constructor method to include Data Grid View customisations                   
    [DONE]            4. ReadData() called from FILE > OPEN menu item
    [DONE]            5. DisplayCellData() called from FILE > OPEN menu item
    [DONE]            6. WriteData() called from FILE > SAVE and FILE > SAVE AS
    [DONE]            7. RAF_WriteData() called from RAF Button event handler                                
    [DONE]            8. LinearSearch() called from Find Button event handler
    [DONE]            9. BinarySearch() called from Find Button event handler
    [DONE]            10. ClearStudentData() called from Clear Button event handler and FILE > OPEN
    [DONE]            11. ExitForm() called from Exit Button event handler
    [DONE]            12. Event handlers to buttons 

    Testing Plan (functionality - alpha - in house)
                1. Launch app and use FILE > OPEN to read .csv external file
                          Display of data seen in text boxes and data grid view
                2. Use File > Open to read a .jpg image file
                          Display error message in pop-up window
                3. Use File > Save as
                4. Use File > Save
                5. Use File > Exit
                6. Clear text boxes and data grid view
                7. Sort student names alphabetically and display with rows/cols
                8. Search for a student name and display
                9. Save binary file version (RAF or 'Random Access File')


*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Classroom_AT3
{
    public partial class Form1 : Form
    {
        //constants
        public const int TOTAL_COLS = 10;
        public const int TOTAL_ROWS = 19;

        //private data for the GUI Form
        private List<Cell> cellList;    // complete cell list
        private List<Cell> studentList; // student-only cell list for sorting/search purposes

        private string currentFilePath; // external file where data comes from and displayed
        private bool sortStatus;        // true-false to track if student data is sorted
        private bool saveStatus;        // true-false to track whether the data has been saved
        private bool allowCellValueChangeEvent;


        /***************************************************************************************
        Method:     Form1() Constructor method
        Purpose:    1. Initialise and set up GUI application
                    2. Customise Data Grid View Table object
                    3. Initialise and set up cellList, studentList and currentFilePath variables
        Input:      void
        ****************************************************************************************/
        public Form1()
        {
            InitializeComponent();
            
            // create columns in DataGridView (add headings)
            for (int col = 0; col < TOTAL_COLS; col++)
            {
                classroom_DataGridView.Columns.Add(col.ToString(), col.ToString());
            }

            
            // add further rows to data grid view (total of 19 required)
            for (int i = 0; i < TOTAL_ROWS - 1; i++)
            {
                classroom_DataGridView.Rows.Add();
            }

            // set up row header numbers starting with 0
            for (int count = 0; count <= (classroom_DataGridView.Rows.Count - 1); count++)
            {
                classroom_DataGridView.Rows[count].HeaderCell.Value = string.Format((count).ToString(), "0");
            }

            // set appropriate row header width (for row header numbers)
            classroom_DataGridView.RowHeadersWidth = 50;
            

            // set up font style and size for the data grid view
            classroom_DataGridView.DefaultCellStyle.Font = new Font("Arial", 10);

            // initialise cellList
            cellList = new List<Cell>();
            // initialise studentList (used for sorting and binary search)
            studentList = new List<Cell>();
            // initialise currentFilePath
            currentFilePath = "C:\\";
            // initialise sortStatus to false
            sortStatus = false;
            // intialiase saveStatus to false
            saveStatus = false;
            //initialise allowCellValueChangeEvent to true
            allowCellValueChangeEvent = true;
            //set enable property of FILE > SAVE menu to false
            saveToolStripMenuItem.Enabled = false;

        }

        /****************************************************************************
        Method:     ReadData()
        Purpose:    1. Clear any existing elements from the cellList List object
                    2. Clear any existing elements from the studentList List object
                    3. Read external file chosen by user and set up data in cellList, 
                      studentList and text boxes
        Input:      void
        Output:     void
      *****************************************************************************/
        private Boolean ReadData()
        {
            //internal (local) variable that indicates whether the 
            //file read proceed ok with no exceptions

            bool isReadOK = true;
            ClearStudentData();

            //read external file 
            try
            {
                //read file using StreamReader. Reads file line by line
                using (StreamReader file = new StreamReader(currentFilePath))
                {
                    int counter = 0;
                    string line = "";
                    allowCellValueChangeEvent = false;

                    while ((line = file.ReadLine()) != null)
                    {

                        //read in the line and use the method Split() to convert to array
                        string[] lineArray = line.Split(',');

                        if (counter < 4)
                        {
                            //0. teacher name
                            //1. class
                            //2. room
                            //3. date



                            if (lineArray.Length > 0)
                            {
                                //for teacher, classNbr, roomNbr and classDate info
                                switch (counter)
                                {
                                    case 0:
                                        teacher_TextBox.Text = lineArray[1];
                                        break;
                                    case 1:
                                        class_TextBox.Text = lineArray[1];
                                        break;
                                    case 2:
                                        room_TextBox.Text = lineArray[1];
                                        break;
                                    case 3:
                                        date_TextBox.Text = lineArray[1];
                                        break;
                                    default:
                                        //nothing
                                        break;
                                }//end switch case
                            }

                        }
                        else //after 4th line (data grid content)
                        {
                            int col = Int32.Parse(lineArray[0]);
                            int row = Int32.Parse(lineArray[1]);
                            string cellValue = lineArray[2];
                            string cellColour = "";

                            if (cellValue.Equals("BKGRND FILL"))
                            {
                                cellColour = lineArray[3];
                            }

                            //add new Cell instance to cellList

                            Cell newCell = new Cell(col, row, cellValue, cellColour);

                            cellList.Add(newCell);


                            //check if the line refers to a student and add into studentList
                            if (!cellValue.Equals("BKGRND FILL"))
                            {
                                if (!cellValue.Equals("Front Desk"))
                                {
                                    //accumulates only students
                                    studentList.Add(newCell);
                                }
                            }//end if statement
                        }
                        //increment counter
                        counter++;

                    }//end while loop
                    file.Close();
                }//end of using statement
            }//end try block
            catch (IOException ioe)
            {
                isReadOK = false;
                MessageBox.Show("ERROR: Problem in reading the external file: " +
                                currentFilePath, "ERROR!");
                //output in console panel the summarised message
                Console.WriteLine(ioe.Message);
            }
            catch (Exception exc)
            {
                isReadOK = false;
                MessageBox.Show("ERROR: Problem in reading the external file: " +
                    currentFilePath + "\n" + exc.Message, "ERROR!");

                //output in console panel the summarised message
                Console.WriteLine(exc.Message);
            }

            //return isReadOk boolean local variable
            allowCellValueChangeEvent = true;
            return isReadOK;

        }//end ReadData() Method

        /****************************************************************
       Method:     RAF_WriteData()
       Purpose:    Write to external file a binary version of the cellList data
       Input:      string fileName (file to write to)
       Output:     void
       *****************************************************************/
        private void RAF_WriteData(string fileName)
        {
            // get data to write
            string dataToWrite = "Teacher:," + teacher_TextBox.Text + "\r\n";
            dataToWrite += "Class:," + class_TextBox.Text + "\r\n";
            dataToWrite += "Room:," + room_TextBox.Text + "\r\n";
            dataToWrite += "Date:," + date_TextBox.Text + "\r\n";
            if (cellList.Count > 0)
            {
                for (int i = 0; i < cellList.Count; i++)
                {
                    if (i == cellList.Count - 1)
                    {
                        dataToWrite += cellList[i].ToString();
                    }
                    else
                    {
                        dataToWrite += cellList[i].ToString() + "\r\n";
                    }
                }

                try
                {
                    // FileStream object (sets up file stream with target file name usually in .bin or .dat format)
                    // FileMode.Append means putting the stream in append mode (to write content which is added to any pre-existing content)
                    // FileMode.Create means over-writing the existing content in the binary data file
                    FileStream fstream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                    //create a binary writer object
                    BinaryWriter bwStream = new BinaryWriter(fstream);
                    //set file position where to write data
                    //fstream.Position = pos * size;
                    //write data
                    bwStream.Write(dataToWrite);
                    //close objects
                    bwStream.Close();
                    fstream.Close();
                    MessageBox.Show("Classroom data successfully written to random access file " + fileName, "SUCCESS - Random Access File written!");
                }

                catch (Exception e)
                {
                    MessageBox.Show("ERROR: Classroom data NOT written to random access file " + fileName, "ERROR - Problem in writing to random access file");
                    Console.WriteLine(e.StackTrace);
                }

            }
        } // end RAF_WriteData() method

        /****************************************************************
        Method:     WriteData()
        Purpose:    Save class data to external .csv file
        Input:      int type (0=existing file to write=0;another file to write=1)
        Output:     void
        *****************************************************************/
        private string WriteData()
        {

            //assemble the data as one string variable for writing 

            string classDataToSave = "Teacher:," + teacher_TextBox.Text + ",,\r\n";
            classDataToSave += "Class: ," + class_TextBox.Text + ",,\r\n";
            classDataToSave += "Room: ," + room_TextBox.Text + ",,\r\n";
            classDataToSave += "Date: ," + date_TextBox.Text + ",,\r\n";

            if (cellList.Count > 0)
            {
                for (int i = 0; i < cellList.Count; i++)
                {
                    classDataToSave += cellList[i].ToString() + "\r\n";
                }
            }

            return classDataToSave;

        }//end WriteData() method

        /****************************************************************
        Method: DisplayCellData() --- called from FILE > OPEN menu item
        Purpose: Display cellList data in the Data Grid View
        Input: void
        Output: void
        *****************************************************************/

        private void DisplayCellData()
        {
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            style.BackColor = Color.LightBlue;
            style.ForeColor = Color.Black;

            //loop through the cell list to display content
            allowCellValueChangeEvent = false;

            for (int i = 0; i < cellList.Count; i++)
            {
                if (cellList[i].CellValue.Equals("BKGRND FILL"))
                {
                    classroom_DataGridView.Rows[cellList[i].RowNbr].Cells[cellList[i].ColumnNbr].Style = style;
                }
                else
                {
                    classroom_DataGridView.Rows[cellList[i].RowNbr].Cells[cellList[i].ColumnNbr].Value = cellList[i].CellValue;
                }
            }

            allowCellValueChangeEvent = true;


        }//end DisplayCellData()

        /*******************************************
        Method:     BinarySearch()
        Purpose:    Searches for a students's name in the studentList object 
                    and returns -1 if not found, index position if found
                    Seach technique used is the binary search, but requires a sorted
                    list(by student) to do the search.
        Input:     string searchName -- name of the recycler to search for
        Output:    int foundIndex
        ************************* ******************************************/
        private int BinarySearch(string nameToSearch)
        {
            //min and max indexes
            int minimum = 0;
            int maximum = studentList.Count - 1;
            int midNum;
            int foundIndex = -1;
            bool foundStatus = false;

            while (!foundStatus && minimum <= maximum)
            {
                midNum = (minimum + maximum) / 2;
                if (nameToSearch.CompareTo(studentList[midNum].CellValue) < 0)
                {
                    maximum = midNum - 1;
                }
                else if (nameToSearch.CompareTo(studentList[midNum].CellValue) > 0)
                {
                    minimum = midNum + 1;
                }
                else if (nameToSearch.CompareTo(studentList[midNum].CellValue) == 0)
                {
                    foundIndex = midNum;
                    foundStatus = true;
                }

            }
            return foundIndex;
        }//end binary search method

        private void ClearStudentData()
        {
            //remove only the students from the cellList
            for (int i = 0; i < studentList.Count; i++)
            {
                cellList.Remove(studentList[i]);

            }

            //remove all students from student list
            studentList.Clear();
        }//end ClearStudentData()

        private void ExitForm()
        {
            if (System.Windows.Forms.Application.MessageLoop)
            {
                // WinForms app
                System.Windows.Forms.Application.Exit();
            }
            else
            {
                // Console app
                System.Environment.Exit(1);
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (allowCellValueChangeEvent)
            {
                // Index position of selected row (row location of the edited cell)
                int selectedRowIndex = classroom_DataGridView.CurrentCell.RowIndex;
                //Index position of selected column (location of the edited cell)
                int selectedColIndex = classroom_DataGridView.CurrentCell.ColumnIndex;
                //changed cell value as a string
                string changedCellStrValue =
                classroom_DataGridView.Rows[selectedRowIndex].Cells[selectedColIndex].Value.ToString();
                bool cellDeleted = true;

                //alter the cell value of the cell (selected row and colmn)
                for (int i = 0; i < cellList.Count; i++)
                {
                    if (cellList[i].RowNbr == selectedRowIndex && cellList[i].ColumnNbr == selectedColIndex)
                    {
                        cellDeleted = false;
                        
                        cellList[i].CellValue = changedCellStrValue;

                    }
                                            
                }

                //creates new instance if student of the selected row/column has been deleted
                if (cellDeleted)
                {
                    Cell newCell = new Cell(selectedColIndex, selectedRowIndex, changedCellStrValue, "");

                    cellList.Add(newCell);
                }

                //enable save strip menu to save changes
                saveToolStripMenuItem.Enabled = true;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //checks if there are unsaved changes
            if (saveToolStripMenuItem.Enabled)
            {
                DialogResult result = MessageBox.Show("You have unsaved changes to this classroom, Do you wish to save these changes?", "Save?",
                        MessageBoxButtons.YesNo);

                if (result == DialogResult.No)
                {
                    ExitForm();
                }
                else
                {
                    //save dataGridView to external file
                    try
                    {
                        // get file content for saving
                        string fileContent = WriteData();

                        if (!string.IsNullOrEmpty(fileContent))
                        {
                            File.WriteAllText(currentFilePath, fileContent);

                            allowCellValueChangeEvent = true;

                            saveToolStripMenuItem.Enabled = false;


                            MessageBox.Show("Class data saved to " + currentFilePath, "FILE SAVE SUCCESSFUL!");

                            saveStatus = true;

                        }
                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show("Could not save data to " + currentFilePath, "FILE SAVE FAILED!");
                    }

                    ExitForm();
                }
            }
            else
            {
                ExitForm();
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //File > Open > Select .csv file
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = currentFilePath;
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                currentFilePath = openFileDialog.FileName;

                

                ReadData();

                DisplayCellData();

            }

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //save dataGridView to external file
            try
            {
                // get file content for saving
                string fileContent = WriteData();

                if (!string.IsNullOrEmpty(fileContent))
                {
                    File.WriteAllText(currentFilePath, fileContent);

                    allowCellValueChangeEvent = true;

                    saveToolStripMenuItem.Enabled = false;


                    MessageBox.Show("Class data saved to " + currentFilePath, "FILE SAVE SUCCESSFUL!");

                    saveStatus = true;

                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Could not save data to " + currentFilePath, "FILE SAVE FAILED!");

            }

        }

        private void clear_Button_Click(object sender, EventArgs e)
        {
            if (studentList.Count <= 0)
            {
                MessageBox.Show("No student data to clear!", "NO STUDENT DATA");
            }
            else
            {

                DialogResult result = MessageBox.Show("You are about to remove all students from this classroom, Do you wish to continue?", "Remove all students?",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {

                    for (int i = 0; i < cellList.Count; i++)
                    {
                        if (!cellList[i].CellValue.Equals("Front Desk"))
                        {
                            if (!cellList[i].CellValue.Equals("BKGRND FILL"))
                            {
                                cellList[i].CellValue = "";
                            }
                        }
                    }

                    DisplayCellData();

                    ClearStudentData();
                }
            }
        }

        private void saveChanges_Button_Click(object sender, EventArgs e)
        {
            if (cellList.Count <= 0)
            {
                MessageBox.Show("No class data to save!", "NO CLASS DATA");
            }
            else
            {  
                    //save dataGridView to external file
                    try
                    {
                        // get file content for saving
                        string fileContent = WriteData();

                        if (!string.IsNullOrEmpty(fileContent))
                        {
                            File.WriteAllText(currentFilePath, fileContent);

                            allowCellValueChangeEvent = false;

                            saveToolStripMenuItem.Enabled = false;

                            MessageBox.Show("Class data saved to " + currentFilePath, "FILE SAVE SUCCESSFUL!");

                            saveStatus = true;
                        }
                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show("Could not save data to " + currentFilePath, "FILE SAVE FAILED!");
                        // Console.WriteLine(exc.StackTrace);
                    }//end try catch block
             }//end external else
        }// end saveChanges_Button_Click() Method






        private void sort_Button_Click(object sender, EventArgs e)
        {

            string sortedList = "Student\t\tRow\t\tCol\n";
            

            if (studentList.Count <= 0)
            {
                MessageBox.Show("No student data to sort!", "NO STUDENT DATA");
            }
            else
            {
                studentList.Sort();
                sortStatus = true;

                for (int i = 0; i < studentList.Count; i++)
                {
                    sortedList += studentList[i].ToPopUpDisplayString() + "\n";
                }

                MessageBox.Show(sortedList);
            }
            
        }

        private void find_Button_Click(object sender, EventArgs e)
        {
            int foundIndex = BinarySearch(find_TextBox.Text);

            string popUpListingMessage = "Student List - Search: " + find_TextBox.Text + "\n\n\n\n" +
                                                         "Student\t\tRow\t\tCol\n";
            int counter = 0;




            if (studentList.Count <= 0)
            {
                MessageBox.Show("No student data available to search!", "NO STUDENT DATA");
            }
            else
            {
                if (string.IsNullOrEmpty(find_TextBox.Text))
                {
                    MessageBox.Show("Require a student name in the search field", "ERROR!");
                }
                else
                {
                    for (int j = 0; j < studentList.Count; j++)
                    {
                        if (!studentList[j].CellValue.Equals(find_TextBox.Text))
                        {
                            counter++;
                        }
                    }


                    if (counter == studentList.Count)
                    {
                        MessageBox.Show("Student " + find_TextBox.Text + " Not found", "STUDENT NOT FOUND");
                    }
                    else
                    {
                        if (sortStatus)
                        {

                            for (int i = 0; i < studentList.Count; i++)
                            {
                                if (i == foundIndex)
                                {
                                    popUpListingMessage += studentList[i].ToPopUpDisplayString() + "       < FOUND\n";
                                }
                                else
                                {
                                    popUpListingMessage += studentList[i].ToPopUpDisplayString() + "\n";
                                }
                            }//end for loop

                            MessageBox.Show(popUpListingMessage, "STUDENT SEARCH");
                        }
                        else
                        {
                            for (int i = 0; i < studentList.Count; i++)
                            {
                                if (studentList[i].CellValue.Equals(find_TextBox.Text))
                                {
                                    popUpListingMessage += studentList[i].ToPopUpDisplayString() + "       < FOUND\n";

                                }
                                else
                                {
                                    popUpListingMessage += studentList[i].ToPopUpDisplayString() + "\n";

                                }

                            }

                            MessageBox.Show(popUpListingMessage, "STUDENT SEARCH");
                        }

                    }
                }
            }
        }

        private void saveRAF_Button_Click(object sender, EventArgs e)
        {
            if (cellList.Count <= 0)
            {
                MessageBox.Show("No class data available to save in binary format!", "NO CLASS DATA");
            }
            else
            {
                RAF_WriteData("binaryData.dat");
            }
        }

        private void exit_Button_Click(object sender, EventArgs e)
        {

            //checks if there are unsaved changes
            if (saveToolStripMenuItem.Enabled)
            {
                DialogResult result = MessageBox.Show("You have unsaved changes to this classroom, Do you wish to save these changes?", "Save?",
                        MessageBoxButtons.YesNo);

                if (result == DialogResult.No)
                {
                    ExitForm();
                }
                else
                {
                    //save dataGridView to external file
                    try
                    {
                        // get file content for saving
                        string fileContent = WriteData();

                        if (!string.IsNullOrEmpty(fileContent))
                        {
                            File.WriteAllText(currentFilePath, fileContent);

                            allowCellValueChangeEvent = true;

                            saveToolStripMenuItem.Enabled = false;


                            MessageBox.Show("Class data saved to " + currentFilePath, "FILE SAVE SUCCESSFUL!");

                            saveStatus = true;

                        }
                    }
                    catch (Exception exc)
                    {
                        MessageBox.Show("Could not save data to " + currentFilePath, "FILE SAVE FAILED!");
                        // Console.WriteLine(exc.StackTrace);
                    }

                    ExitForm();
                }
            }
            else
            {
                ExitForm();
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // get file content for saving
            string fileContent = WriteData();
            // save as (save data grid view data in a differently named file)
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            // target existing directory path
            saveFileDialog.InitialDirectory = currentFilePath;
            saveFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.FilterIndex = 2;
            saveFileDialog.RestoreDirectory = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Get the path of specified file and set to currentFilePath
                currentFilePath = saveFileDialog.FileName;
                try
                {
                    // Write to the specified file
                    System.IO.File.WriteAllText(currentFilePath, fileContent);
                    
                    

                    MessageBox.Show("Class data saved to " + currentFilePath,
                    "FILE SAVE AS SUCCESSFUL!");
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Could not save data to " + currentFilePath,
                    "FILE SAVE AS FAILED!");

                }
            }

        }

        private void teacher_TextBox_TextChanged(object sender, EventArgs e)
        {
            if (allowCellValueChangeEvent)
            {
                saveToolStripMenuItem.Enabled = true;
            }
        }

        private void class_TextBox_TextChanged(object sender, EventArgs e)
        {
            if (allowCellValueChangeEvent)
            {
                saveToolStripMenuItem.Enabled = true;
            }
        }

        private void room_TextBox_TextChanged(object sender, EventArgs e)
        {
            if (allowCellValueChangeEvent)
            {
                saveToolStripMenuItem.Enabled = true;
            }
        }

        private void date_TextBox_TextChanged(object sender, EventArgs e)
        {
            if (allowCellValueChangeEvent)
            {
                saveToolStripMenuItem.Enabled = true;
            }
        }
    }
}
