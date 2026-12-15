namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name:Shane Andres
         * Date: December 2026
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub:https://github.com/whoshaniee/AndresLab5 
         * */

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;
            //add your name to end of form title
            this.Text += " by Shane Andres";
        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            //call the function
            ClearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //call the function
            ClearStats();
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;
            //call ftn RollDice, placing returned number into integers
            dice1 = RollDice();
            dice2 = RollDice();

            //place integers into labels
            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();

            // call ftn GetName sending total and returning name
            string name = GetName(dice1 + dice2);

            //display name in label
            lblRollName.Text = name;
        }

        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void ClearOneRoll()
        {
            //clear the dice and roll name labels
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }


        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void ClearStats()
        {
            //reset numeric up down to minimum value
            nudNumber.Value = nudNumber.Minimum;

            //uncheck seed value
            chkSeed.Checked = false;

            //clear the labels
            lblPass.Text = "";
            lblFail.Text = "";
            lblAverage.Text = "";

            //clear the listbox
            lstMarks.Items.Clear();
        }

        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
            //generate and return a random number from 1 to 6
            return rand.Next(1, 7);
        }

        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string GetName(int total)
        {
            //declare variable for the roll name
            string name;

            //determine the name based on the total
            switch (total)
            {
                case 2:
                    name = "Snake Eyes";
                    break;

                case 3:
                    name = "Litle Joe";
                    break;

                case 5:
                    name = "Fever";
                    break;

                case 7:
                    name = "Most Common";
                    break;

                case 9:
                    name = "Center Field";
                    break;

                case 11:
                    name = "Yo-leven";
                    break;

                case 12:
                    name = "Boxcars";
                    break;

                default:
                    name = "No special name";
                    break;
            }

            //return the name of the roll
            return name;
        }

        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean
            bool present1 = DataPresent(lblDice1.Text);
            bool present2 = DataPresent(lblDice2.Text);

            //if data present in both labels, call SwapData sending both strings
            if (present1 && present2)
            {
                string dice1 = lblDice1.Text;
                string dice2 = lblDice2.Text;

                SwapData(ref dice1, ref dice2);

                //put data back into labels
                lblDice1.Text = dice1;
                lblDice2.Text = dice2;
            }
            //if data not present in either label display error msg
            else
            {
                MessageBox.Show("Please roll the dice first.");
            }
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string data)
        {
            //check if the string contains data
            return data != "";
        }

        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string data1, ref string data2)
        {
            //store the first value temporarily
            string temp = data1;

            //swap the values
            data1 = data2;
            data2 = temp;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array
            int number = (int)nudNumber.Value;
            int[] marks = new int[number];
            int pass, fail;
            int index = 0;
            double average;

            //check if seed value
            if (chkSeed.Checked)
            {
                rand = new Random(1000);
            }

            //clear the listbox
            lstMarks.Items.Clear();

            //fill array using random number
            while (index < marks.Length)
            {
                marks[index] = rand.Next(40, 101);
                lstMarks.Items.Add(marks[index]);
                index++;
            }

            //call CalcStats sending and returning data
            average = CalcStats(marks, out pass, out fail);

            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 
            lblAverage.Text = average.ToString("F2");
            lblPass.Text = pass.ToString();
            lblFail.Text = fail.ToString();

        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            //check if One Roll is selected
            if (radOneRoll.Checked)
            {
                //show One Roll and hide Mark Stats
                grpOneRoll.Visible = true;
                grpMarkStats.Visible = false;

                //clear One Roll
                ClearOneRoll();
            }
            else
            {
                //hide One Roll and show Mark Stats
                grpOneRoll.Visible = false;
                grpMarkStats.Visible = true;

                //clear Mark Stats
                ClearStats();
            }
        }

        private void chkSeed_CheckedChanged(object sender, EventArgs e)
        {
            //check if seed value is selected
            if (chkSeed.Checked)
            {
                //ask the user if they want to use a seed value
                DialogResult answer = MessageBox.Show(
                    "Do you want to use a seed value?",
                    "Seed Value",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                //uncheck the checkbox if the answer is No
                if (answer == DialogResult.No)
                {
                    chkSeed.Checked = false;
                }
            }
        }

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
        private double CalcStats(int[] marks, out int pass, out int fail)
        {
            //initialize variables
            int total = 0;
            pass = 0;
            fail = 0;

            //loop through each mark in the array
            foreach (int mark in marks)
            {
                //add mark to total
                total += mark;

                //check if mark is pass or fail
                if (mark >= 60)
                {
                    pass++;
                }
                else
                {
                    fail++;
                }
            }

            //calculate the average
            double average = (double)total / marks.Length;

            //return the average
            return average;
        }
    }
}
