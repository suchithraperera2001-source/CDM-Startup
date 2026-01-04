using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace CDM_Startup
{
    public partial class Startup : Form
    {

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        public Startup()
        {
            InitializeComponent();
        }

        string FilePath_Service;
        string FilePath_CDMTEST;

        int C1 = 0;
        int C2 = 0;
        int C3 = 0;
        private void Startup_Load(object sender, EventArgs e)
        {
            try
            {
                //TopMost = true;

                this.WindowState = FormWindowState.Minimized;
                timer1.Start();

                FilePath_Service = File.ReadAllText("Path/CDMSERVICE.txt");
                FilePath_CDMTEST = File.ReadAllText("Path/CDMTEST.txt");
            }
            catch(Exception ex)
            {
                exception.Visible = true;
                exception.Text = "Error: " + ex.Message.ToString();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            app1Start();
        }

        private void app1Start()
        {
            try
            {
                timer1.Stop();
                Process[] app1 = Process.GetProcessesByName("EYECoordinator");
                //Process[] app1 = Process.GetProcessesByName("notepad");
                Process[] app2 = Process.GetProcessesByName("CDM_SERVICE");

                if (app1.Length > 0)
                {
                    status.Visible = true;  
                    status.Text = "eCat is running...";

                    C1++;

                    if(app2.Length == 0)
                    {
                        if (File.Exists(FilePath_Service))
                        {
                            status_2.Visible = true;
                            Process.Start(FilePath_Service);
                            timer2.Start();
                            exception.Visible = false;
                        }
                        else
                        {
                            status_2.Visible = true;
                            status_2.Text = "Error appear while opening the CDM Service";
                            exception.Visible = true;
                            exception.Text = "CDM_Service file path not exist...";
                            timer1.Start();
                        }
                    }
                    else
                    {
                        status_2.Text = "CDM SERVICE Running...";
                        timer2.Start();
                    }
                }
                else
                {
                    //timer1.Start();
                    status.Visible = true;
                    status.Text = "eCat is starting...";
                    exception.Visible = false;

                    if(C1 == 480)
                    {
                        // Restart the computer
                        exception.Visible = true;
                        exception.Text = "Failed to start eCat, Restarting the computer...";
                        Process.Start("shutdown", "/r /t 5");
                    }
                }
            }
            catch (Exception ex)
            {
                timer1.Start();
                exception.Visible = true;
                exception.Text = "Error: " + ex.Message.ToString();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            app2Start();
        }

        private void app2Start()
        {
            try
            {
                timer2.Stop();
                Process[] app2 = Process.GetProcessesByName("CDM_SERVICE");
                Process[] app3 = Process.GetProcessesByName("GRGCDMTEST");

                C2++;

                if (app2.Length > 0)
                {
                    status_2.Text = "CDM Service is running...";

                    if(app3.Length == 0)
                    {
                        if (File.Exists(FilePath_CDMTEST))
                        {
                            status_3.Visible = true;
                            Process.Start(FilePath_CDMTEST);
                            timer3.Start();
                            exception.Visible = false;
                        }
                        else
                        {
                            status_3.Visible = true;
                            status_3.Text = "Error appear while opening the CDMTEST...";
                            exception.Visible = true;
                            exception.Text = "CDMTEST file path not exist...";
                            timer2.Start();
                        }
                    }
                    else
                    {
                        status_3.Visible = true;
                        status_3.Text = "CDMTEST is Running...";
                        timer2.Stop();
                        this.Close();
                    }
                }
                else
                {
                    status_2.Text = "CDM SERVICE is Starting...";
                    exception.Visible = false;

                    if(C2 == 5)
                    {
                        timer1.Start();
                        timer2.Stop();
                        status_2.Text = "Failed to start CDM SERVICE, Re-Trying...";
                    }
                }
            }
            catch (Exception ex)
            {
                exception.Visible = true;
                exception.Text = "Error " + ex.Message.ToString();
                timer2.Start();
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            app3Start();
        }

        private void app3Start()
        {
            try
            {
                Process[] app3 = Process.GetProcessesByName("GRGCDMTEST");

                if (app3.Length > 0)
                {
                    status_3.Text = "CDMTEST is running...";
                    timer3.Stop();
                    this.Close();
                    exception.Visible = false;
                }
                else
                {
                    status_3.Text = "CDMTEST is starting...";
                    exception.Visible = false;

                    C3++;

                    if(C3 == 120)
                    {
                        status_3.Text = "Failed to start CDMTEST Re-Trying...";
                        timer2.Start();
                        timer3.Stop();
                    }
                }
            }
            catch(Exception ex)
            {
                exception.Visible = true;
                exception.Text = "Error " + ex.Message.ToString();
                timer3.Start();
            }
        }
    }
}
