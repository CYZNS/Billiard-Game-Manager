using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Billiard_Game_Manager
{
    public partial class Form1 : Form
    {
        bool[] isAvailable = { true, true, true, true, true, true, true, true };
        private TableData[] tables;
        public Form1()
        {
            InitializeComponent();
            tables = new TableData[] { new TableData(lbPlayer1,lbTime1,10,timer1,0,btnStart1), new TableData(lbPlayer2,lbTime2,10,timer2,0,btnStart2) , 
                new TableData(lbPlayer3,lbTime3,10,timer3,0,btnStart3) , new TableData(lbPlayer4,lbTime4,10, timer4,0,btnStart4) 
                , new TableData(lbPlayer5,lbTime5,10,timer5,0,btnStart5) , new TableData(lbPlayer6,lbTime6,10,timer6,0,btnStart6) , 
                new TableData(lbPlayer7,lbTime7,10,timer7,0,btnStart7) , new TableData(lbPlayer8,lbTime8,10,timer8,0,btnStart8) };

        }
        public struct TableData
        {
            public Label playerName;
            public Label time;
            public double PricePerHour;
            public Timer timer;
            public int timeInSeconds;
            public System.Windows.Forms.Button btnStart;

            public TableData(Label playername, Label time, double PricePerHour,Timer timer,int timeInSeconds, System.Windows.Forms.Button button)
            {
                this.playerName = playername;
                this.time = time;
                this.PricePerHour = PricePerHour;
                this.timer = timer;
                this.timeInSeconds = timeInSeconds;
                this.btnStart = button;
            }

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            lbDate.Text = DateTime.UtcNow.AddHours(3).ToString();
            
        }
        private void txtPlayerName_Enter(object sender, EventArgs e)
        {
            txtPlayerName.Text = "";
        }
        private void txtPrice_Enter(object sender, EventArgs e)
        {
            txtPrice.Text = "";

        }
       private bool isFull()
        {
             int index = Array.IndexOf(isAvailable, true);
            return (index == -1) ? true : false;
        }
        private int firstAvailableTable()
        {
            if (!isFull())
            {
                int index = Array.IndexOf(isAvailable, true);

                isAvailable[index] = false;
                return index;
            }
            else
                MessageBox.Show("all tables are full");
            return -1;
            
        }
        private void SetupTable(int index)
        {
            tables[index].playerName.Text = $"Current Player: {txtPlayerName.Text}";
            tables[index].PricePerHour = Convert.ToInt32(txtPrice.Text);
            tables[index].time.Text = "00:00:00";
        }  
        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtPrice.Text = "10";
            int index = firstAvailableTable();
            if(index != -1)
            {
                SetupTable(index);
                tables[index].btnStart.Enabled = true;
                resetTextBoxes();
            }
           
        }
        private void resetTextBoxes()
        {
            txtPlayerName.Text = "Player Name:";
            txtPrice.Text = "Rate($/HR)";
            txtPlayerName.Focus();
        }
        private void resetTable(int tableNumber)
        {
            tables[tableNumber].playerName.Text = "Current Player____";
            tables[tableNumber].timer.Stop();
            tables[tableNumber].time.Text = "00:00:00";
            tables[tableNumber].PricePerHour = 10;
            

        }
        private void removeTableFromQueue(int tableNumber)
        {
            isAvailable[tableNumber] = true;
        }
        private void endTable(System.Windows.Forms.Button EndButton)
        {
            int tableNumber = Convert.ToInt32(EndButton.Tag);
            tables[tableNumber].btnStart.Enabled = false;
            resetTable(tableNumber);
            showFinalPrice(tables[tableNumber].PricePerHour, tables[tableNumber].timeInSeconds,tableNumber);
            removeTableFromQueue(tableNumber);
            
        }
         private void pauseTable(System.Windows.Forms.Button PauseButton)
         {
            int tableNumber = Convert.ToInt32(PauseButton.Tag);
            tables[tableNumber].btnStart.Enabled = true;
            tables[tableNumber].timer.Stop();
         }
        private void startTable(System.Windows.Forms.Button StartButton )
        {
            StartButton.Enabled = false;
            int tableNumber = Convert.ToInt32(StartButton.Tag);
            tables[tableNumber].timer.Start();
        }
        private double calculatePrice(double pricePerHour, double timeInSeconds)
        {
            double price = 0.0;
            double timeInHours = timeInSeconds / 3600.0;
            price = pricePerHour * timeInHours;
            return price;

        }
        private void showFinalPrice(double pricePerHour, double timeInSeconds,int tableNumber)
        {
            MessageBox.Show($"Final Price for Table {tableNumber+1} : {calculatePrice(pricePerHour, timeInSeconds)}","Receipt");
        }
        private void btnEnd_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button EndclickedButton = sender as System.Windows.Forms.Button;
            
            endTable(EndclickedButton);
            
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button StartButtonClicked = sender as System.Windows.Forms.Button;

            startTable(StartButtonClicked);
        }
        private void btnPause_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button PauseButtonClicked = sender as System.Windows.Forms.Button;
            pauseTable(PauseButtonClicked);
        }
        public string FormatTime(int totalSeconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
            return time.ToString(@"hh\:mm\:ss");
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            Timer timer = sender as Timer;
            int tableNumber = Convert.ToInt32(timer.Tag);
            tables[tableNumber].timeInSeconds++;
            tables[tableNumber].time.Text = FormatTime(tables[tableNumber].timeInSeconds);
        }
        private void txtPrice_Validated(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtPrice.Text) || (int.TryParse(txtPrice.Text, out int result) == false)&&txtPrice.Text!="Rate($/HR)")
            {
                errorProvider1.SetError(txtPrice, "please integer value");
                txtPrice.Clear();
            }
            else
                errorProvider1.SetError(txtPrice, "");

        }
        private void txtPlayerName_Leave(object sender, EventArgs e)
        {
            if (txtPlayerName.Text == "")
                txtPlayerName.Text = "Player Name:";
        }
    }
}
