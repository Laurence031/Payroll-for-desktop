namespace payrollfinals.Forms
{
    public partial class Form1 : Form
    {
        // Dito sine-save ang "Stay Signed In" (username lang, walang password)
        private static readonly string SessionFile = GetSessionFilePath();

        private static string GetSessionFilePath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string folder = Path.Combine(appData, "PayrollFinals");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "session.txt");
        }
        private static readonly string[,] Users = {
            { "Westbridge staff", "sarcasm123" },
            { "Westbrige faculty", "02152009" },
            { "Westbridge CEO", "02152009" }
        };

        private System.Windows.Forms.Timer fadeOutTimer =
            new System.Windows.Forms.Timer();

        private string? _savedUser;

        public Form1()
        {
            InitializeComponent();
            // fadeOutTimer.Interval = 20;
            //  fadeOutTimer.Tick += fadeOutTimer_Tick;

            // Kung may naka-save na session, hindi ipapakita ang login
            // _savedUser = ReadSavedUser();

            //    Load += (s, e) =>
            //   {
            //       if (_savedUser != null) Opacity = 0;
            //   };

            //    Shown += (s, e) =>
            //    {
            //  if (_savedUser == null) return;

            //    string user = _savedUser;
            //        _savedUser = null;

            //    OpenMain(user);
            //    Hide();
            //         Opacity = 1;
            //  };
            //   }

            //private void fadeOutTimer_Tick(object? sender, EventArgs e) //nag add ng animation para sa fade out effect
            //   {
            //    if (this.Opacity > 0.05)
            //    {
            //     this.Opacity -= 0.05;
            //     }
            //    else
            //   {
            //     fadeOutTimer.Stop();
            //    this.Opacity = 0;
            //    this.Hide();
            //   this.Opacity = 1;
            //   }
            //   }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            for (int row = 0; row < Users.GetLength(0); row++)
            {
                string username = Users[row, 0];
                string password = Users[row, 1];

                if (Textbox1name.Text == username && Textbox2pass.Text == password)
                {
                    // Stay Signed In: username lang ang sine-save
                    if (checkBox1.Checked)
                        File.WriteAllText(SessionFile, username);
                    else if (File.Exists(SessionFile))
                        File.Delete(SessionFile);

                    OpenMain(username);

                    fadeOutTimer.Start();
                    this.Hide();

                    return; // Tapos na pagkatapos ng matagumpay na login
                }
            }

            // Tatakbo lang ito kung walang tumugmang account
            label8.Text = "Invalid username or password.";
            label8.Visible = true;
            Textbox1name.Clear();
            Textbox2pass.Clear();
        }

        // Binubuksan ang MainForm para sa username
        private void OpenMain(string username)
        {
            string initials = "";
            string[] words = username.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
                initials += char.ToUpper(word[0]);

            MainForm dashboard = new MainForm();
            dashboard.label5.Text = username + "!";
            dashboard.label4.Text = initials.ToUpper();

            // Kapag isinara ang MainForm at hindi nakabalik sa login, titigil ang buong app
            dashboard.FormClosed += (s, e) =>
            {
                if (!this.Visible) Application.Exit();
            };

            dashboard.Show();
        }

        // Binabasa ang naka-save na session. Kung hindi tama, binubura ito.
        private static string? ReadSavedUser()
        {
            try
            {
                if (!File.Exists(SessionFile)) return null;

                string name = File.ReadAllText(SessionFile).Trim();
                for (int row = 0; row < Users.GetLength(0); row++)
                    if (Users[row, 0] == name) return name;

                File.Delete(SessionFile);
            }
            catch
            {
                // Kung hindi mabasa ang file, magla-login na lang nang normal
            }
            return null;
        }

        // Para sa Logout: binubura ang session at ibinabalik ang login screen
        public void ReturnToLogin()
        {
            fadeOutTimer.Stop();

            try
            {
                if (File.Exists(SessionFile)) File.Delete(SessionFile);
            }
            catch { }

            Textbox1name.Clear();
            Textbox2pass.Clear();
            checkBox1.Checked = false;  
            label8.Visible = false;

            Opacity = 1;
            Show();
            Activate();
        }

        private void Textbox1name_TextChanged(object sender, EventArgs e)
        {

        }
    }
}