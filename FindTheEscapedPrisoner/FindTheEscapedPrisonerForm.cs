using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Timers;
using System.IO;

namespace FindTheEscapedPrisoner
{
    public partial class FindTheEscapedPrisonerForm : Form
    {
        //###############################
        // Instance variable

        // Police instance variables
        /// <summary>
        /// Instance variable for policeman object
        /// </summary>
        private Policeman _police;

        /// <summary>
        /// Instance variable for Bitmap for policeman image
        /// </summary>
        private Bitmap _policeImage;

        /// <summary>
        /// Instance variables for default x and y coordinates for police image in picture box
        /// </summary>
        private int _policeDefaultX = 0;
        private int _policeDefaultY = 0;

        // Small prisoner instance variables
        /// <summary>
        /// Instance variable for small prisoner object
        /// </summary>
        private SmallPrisoner _smallPrisoner;

        /// <summary>
        /// Instance variable for Bitmap for small prisoner image
        /// </summary>
        private Bitmap _smallPrisonerImage;

        /// <summary>
        /// Instance variables for random coordinate X and Y for small prisoner
        /// </summary>
        private int _smallPrisonerX;
        private int _smallPrisonerY;

        // Large prisoner instance variables
        /// <summary>
        /// Instance variable for large prisoner object
        /// </summary>
        private LargePrisoner _largePrisoner;

        /// <summary>
        /// Instance variable for Bitmap for large prisoner image
        /// </summary>
        private Bitmap _largePrisonerImage;

        /// <summary>
        /// Instance variables for random coordinate X and Y for large prisoner
        /// </summary>
        private int _largePrisonerX;
        private int _largePrisonerY;

        // Other instance variables
        /// <summary>
        /// Instance variable to check if small prisoner or large prisoner has been generated
        /// </summary>
        private bool _isSmallPrisonerGenerated;

        /// <summary>
        /// Instance variable for Bitmap for background image
        /// </summary>
        private Bitmap _background;

        /// <summary>
        /// Instance variable for a random object
        /// </summary>
        Random _random = new Random();

        /// <summary>
        /// Instance variable for random number
        /// </summary>
        private int _randomNum;

        /// <summary>
        /// Instance variable for timer
        /// </summary>
        private System.Timers.Timer _gameTimer;


        //###############################
        // Constructor
        public FindTheEscapedPrisonerForm()
        {
            InitializeComponent();

            // Get police name from text box
            string policeName = _policeNameTextBox.Text;

            // new Police object
            _police = new Policeman(policeName);

            // new Police image
            _policeImage = _police.DrawPoliceman();

            // new Small Prisoner object, set to not visible
            _smallPrisoner = new SmallPrisoner(false);

            // new Small Prisoner image
            _smallPrisonerImage = _smallPrisoner.DrawSmallPrisoner();

            // new Large Prisoner object, set to not visible
            _largePrisoner = new LargePrisoner(false);

            // new Large Prisoner object
            _largePrisonerImage = _largePrisoner.DrawLargePrisoner();

            // new Background image
            _background = GenerateBackground();

            // new Timer
            _gameTimer = new System.Timers.Timer();

            // Handle key events at a form level
            this.KeyPreview = true;
            //Reference: https://stackoverflow.com/questions/34759517/does-a-picturebox-not-support-keyboard-events

            // Set initial timer track bar value
            _timerTrackBarValue.Text = (_timerTrackBar.Value * 5).ToString() + " seconds";

            // Set initial search radius bar value
            _searchRadiusTrackBarValue.Text = _searchRadiusTrackBar.Value.ToString() + "x police size";

        }


        //################################
        // Methods

        /// <summary>
        /// Create background for game - 1 of 3 backgrounds chosen. Returns a bitmap of the background. 
        /// </summary>
        public Bitmap GenerateBackground()
        {
            _randomNum = _random.Next(0, 3);

            // If random number is 0, return background Lavender Garden
            if (_randomNum == 0)
            {
                int width = 500;
                int height = 500;
                Bitmap background1 = new Bitmap(width, height);

                // Create a graphics object from Bitmap
                using Graphics graphics1 = Graphics.FromImage(background1);
                byte[] image1 = Resource1.Lavender_Garden;
                using (MemoryStream ms1 = new MemoryStream(image1))
                {
                    Image img1 = Image.FromStream(ms1);
                    graphics1.DrawImage(img1, new Rectangle(0, 0, width, height));
                }
                return background1;
            }
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion

            // If random number if 1, return background River Garden
            else if (_randomNum == 1)
            {
                int width = 500;
                int height = 500;
                Bitmap background2 = new Bitmap(width, height);

                // Create a graphics object from Bitmap
                using Graphics graphics2 = Graphics.FromImage(background2);
                byte[] image2 = Resource1.River_Garden;
                using (MemoryStream ms2 = new MemoryStream(image2))
                {
                    Image img2 = Image.FromStream(ms2);
                    graphics2.DrawImage(img2, new Rectangle(0, 0, width, height));
                }
                return background2;
            }
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion

            // If random number is 2, return background Outpost
            else
            {
                int width = 500;
                int height = 500;
                Bitmap background3 = new Bitmap(width, height);

                // Create a graphics object from Bitmap
                using Graphics graphics3 = Graphics.FromImage(background3);
                byte[] image3 = Resource1.Outpost;
                using (MemoryStream ms3 = new MemoryStream(image3))
                {
                    Image img3 = Image.FromStream(ms3);
                    graphics3.DrawImage(img3, new Rectangle(0, 0, width, height));
                }
                return background3;
            }
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion
        }

        /// <summary>
        /// Generate either small or large prisoner
        /// </summary>
        public void GeneratePrisoner()
        {
            // generate random number between 0 and 1
            _randomNum = _random.Next(0, 2);

            // If random number is 0, generate Small Prisoner
            if (_randomNum == 0)
            {
                _smallPrisoner = new SmallPrisoner(false);
                _smallPrisonerImage = _smallPrisoner.DrawSmallPrisoner();
                _smallPrisonerImage.Tag = _smallPrisoner; // associate small prisoner data with the image so we can get the object properties later

                GenerateRandomSmallPrisonerLocation();

                _isSmallPrisonerGenerated = true; // flag that small prisoner was generated

            }

            // If random number is 1, generate Large Prisoner
            else if (_randomNum == 1)
            {
                _largePrisoner = new LargePrisoner(false);
                _largePrisonerImage = _largePrisoner.DrawLargePrisoner();
                _largePrisonerImage.Tag = _largePrisoner; // associate large prisoner data with the image so we can get the object properties later

                GenerateRandomLargePrisonerLocation();

                _isSmallPrisonerGenerated = false;

            }

            // Tag reference: https://stackoverflow.com/questions/60172292/linking-a-picturebox-to-a-object-from-a-class
            // https://learn.microsoft.com/en-us/dotnet/api/system.drawing.image.tag?view=windowsdesktop-9.0#system-drawing-image-tag
        }

        /// <summary>
        /// Method for when user wins the game
        /// </summary>
        public void Win()
        {
            if (_gameTimer.Enabled) // Check if the game timer is enabled, which would indicate that the game timer is still running
            {
                // Get police name
                string policeName = _policeNameTextBox.Text;

                // Stop timer
                StopTimer();

                // Show winning message
                MessageBox.Show(policeName + " caught the escaped prisoner!", "Congratulations!");

                // Reset controls
                Reset();

                // Unlock buttons
                UnlockButtons();

            }
            else // If the game timer is not enabled, this means that the timer has elapsed, so even though the player found the prisoner, the prisoner has still technically escaped
            {
                // Get police name
                string policeName = _policeNameTextBox.Text;

                // Show message that prisoner escaped
                MessageBox.Show(policeName + " thought the prisoner was found but the timer is up and the prisoner has already escaped...", "Too late!");
            }
            // Reference: https://stackoverflow.com/questions/23045165/determine-if-timer-is-running
        }

        public void Lose()
        {
            // Display lose message
            MessageBox.Show("The prisoner escaped...", "Time is up!");

            // Reset controls
            Reset();

            // Unlock buttons
            UnlockButtons();
        }

        /// <summary>
        /// Generate a random location for small prisoner
        /// </summary>
        public void GenerateRandomSmallPrisonerLocation()
        {
            // Generate random X coordinate within range from 0 to the width of the picture box minus width of small prisoner image to ensure that it fits within the picture box boundaries
            _smallPrisonerX = _random.Next(0, _pictureBoxDisplay.Width - _smallPrisonerImage.Width);
            // Generate random Y coordinate within range from 0 to the height of the picture box minus height of small prisoner image to ensure that it fits within the picture box boundaries
            _smallPrisonerY = _random.Next(0, _pictureBoxDisplay.Height - _smallPrisonerImage.Height);
        }

        /// <summary>
        /// Generate a random location for large prisoner
        /// </summary>
        public void GenerateRandomLargePrisonerLocation()
        {
            // Generate random X coordinate within range from 0 to the width of the picture box minus width of large prisoner image to ensure that it fits within the picture box boundaries
            _largePrisonerX = _random.Next(0, _pictureBoxDisplay.Width - _largePrisonerImage.Width);
            // Generate random Y coordinate within range from 0 to the height of the picture box minus height of large prisoner image to ensure that it fits within the picture box boundaries
            _largePrisonerY = _random.Next(0, _pictureBoxDisplay.Height - _largePrisonerImage.Height);
        }

        /// <summary>
        /// Draw image over background
        /// </summary>
        /// <returns></returns>
        public Bitmap CombineImage()
        {
            // Create new Bitmap object
            Bitmap combinedImage = new Bitmap(_pictureBoxDisplay.Width, _pictureBoxDisplay.Height);

            // Use Graphics object
            using (Graphics g2 = Graphics.FromImage(combinedImage))
            {

                // Check that there is a background
                if (_background != null)
                {
                    g2.DrawImage(_background, new Rectangle(0, 0, combinedImage.Width, combinedImage.Height));
                }

                // Check that there is a small prisoner image and check if associated small prisoner object property is set to visible
                if (_smallPrisonerImage != null && _smallPrisonerImage.Tag is SmallPrisoner _smallPrisoner && _smallPrisoner.Visible)
                {
                    g2.DrawImage(_smallPrisonerImage, new Rectangle(_smallPrisonerX, _smallPrisonerY, _smallPrisonerImage.Width, _smallPrisonerImage.Height));

                    if (_extremeModeCheckBox.Checked) // Check if Extreme Mode check box is checked
                    {
                        GenerateRandomSmallPrisonerLocation(); // Generate a new random position for the small prisoner each time the policeman moves
                    }

                }

                // Check that there is a large prisoner image and check if associated large prisoner object property is set to visible
                if (_largePrisonerImage != null && _largePrisonerImage.Tag is LargePrisoner _largePrisoner && _largePrisoner.Visible)
                {

                    g2.DrawImage(_largePrisonerImage, new Rectangle(_largePrisonerX, _largePrisonerY, _largePrisonerImage.Width, _largePrisonerImage.Height));

                    if (_extremeModeCheckBox.Checked) // Check if Extreme Mode check box is checked
                    {
                        GenerateRandomLargePrisonerLocation(); // Generate a new random position for the large prisoner each time the policeman moves
                    }
                }

                // Draw policeman
                g2.DrawImage(_policeImage, new Rectangle(_policeDefaultX, _policeDefaultY, _policeImage.Width, _policeImage.Height));
            }

            // Reference: https://stackoverflow.com/questions/50463600/c-sharp-image-in-bitmap-to-position-x-y

            // Return a combined image of the above elements 
            return combinedImage;
        }

        /// <summary>
        /// Method to invoke timer for game
        /// </summary>
        public void StartTimer()
        {
            // As long as the track bar value is over 0
            if (_timerTrackBar.Value > 0)
            {
                // New system timer
                _gameTimer = new System.Timers.Timer();

                // Timer should not automatically reset once elapsed
                _gameTimer.AutoReset = false;

                // New elapsed event handler
                _gameTimer.Elapsed += new ElapsedEventHandler(OnTimedEvent);

                // Each interval on the track bar is equivalent to 5000 (5 seconds)
                _gameTimer.Interval = _timerTrackBar.Value * 5000;

                // Start the timer
                _gameTimer.Enabled = true;
            }

            // Reference: https://stackoverflow.com/questions/12535722/what-is-the-best-way-to-implement-a-timer
        }

        /// <summary>
        /// After timer has elapsed
        /// </summary>
        public void OnTimedEvent(object? source, ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                this.Invoke(new MethodInvoker(delegate
                {
                    Lose();
                }));
            }

            // Reference: https://stackoverflow.com/questions/142003/cross-thread-operation-not-valid-control-accessed-from-a-thread-other-than-the

            // Reference: https://stackoverflow.com/questions/12535722/what-is-the-best-way-to-implement-a-timer
        }

        /// <summary>
        /// Stop the timer - used for situations when the timer has not elapsed but we wish the timer to stop counting
        /// </summary>
        public void StopTimer()
        {
            if (_gameTimer != null)
            {
                _gameTimer.Stop();
            }
        }

        /// <summary>
        ///Method to toggle prisoner visibility
        /// </summary>
        public void MakePrisonerVisible()
        {
            // If Make Prisoner Visible checkbox is ticked, change property of small/large prisoner image to true
            if (_visiblePrisonerCheckBox.Checked)
            {
                if (_isSmallPrisonerGenerated && _smallPrisonerImage.Tag is SmallPrisoner _smallPrisoner)
                {
                    _smallPrisoner.Visible = true;
                }

                if (!_isSmallPrisonerGenerated && _largePrisonerImage.Tag is LargePrisoner _largePrisoner)
                {
                    _largePrisoner.Visible = true;
                }
            }

            // If Make Prisoner Visible checkbox is not ticked, ensure property of small/large prisoner image is false
            else if (_visiblePrisonerCheckBox.Checked == false)
            {
                if (_isSmallPrisonerGenerated && _smallPrisonerImage.Tag is SmallPrisoner _smallPrisoner)
                {
                    _smallPrisoner.Visible = false;
                }

                if (!_isSmallPrisonerGenerated && _largePrisonerImage.Tag is LargePrisoner _largePrisoner)
                {
                    _largePrisoner.Visible = false;
                }
            }
        }

        /// <summary>
        /// Determine whether the small/large prisoner is within the policeman search radius
        /// </summary>
        public bool IsPrisonerCaught(int x, int y)
        {
            // Get search radius from track bar
            float searchRadius = _searchRadiusTrackBar.Value;

            // Calculate half of police image dimensions
            float halfPoliceWidth = _policeImage.Width / 2f;
            float halfPoliceHeight = _policeImage.Height / 2f;

            // Calculate centre X and Y coordinates of the police image within the picture box
            float policeCenterX = _policeDefaultX + halfPoliceWidth;
            float policeCenterY = _policeDefaultY + halfPoliceHeight;

            // Check if the small/large prisoner image is within the search radius 
            return x >= policeCenterX - (halfPoliceWidth * searchRadius) && x <= policeCenterX + (halfPoliceWidth * searchRadius) && y >= policeCenterY - (halfPoliceHeight * searchRadius) && y <= policeCenterY + (halfPoliceHeight * searchRadius);
            // Reference: based on WindFarm > WindTurbine > IsPoleClicked code
        }

        /// <summary>
        /// Method to unlock controls after user has won or lost
        /// </summary>
        private void UnlockButtons()
        {
            _policeNameTextBox.Enabled = true;
            _timerTrackBar.Enabled = true;
            _searchRadiusTrackBar.Enabled = true;
            _startButton.Enabled = true;
            _visiblePrisonerCheckBox.Enabled = true;
            _extremeModeCheckBox.Enabled = true;
        }

        /// <summary>
        /// Method to reset settings when player has won or lost
        /// </summary>
        public void Reset()
        {
            // If text box has been filled out
            if (!string.IsNullOrWhiteSpace(_policeNameTextBox.Text))
            {
                // Reset PictureBox display
                _pictureBoxDisplay.Image = null;

                // Stop timer
                StopTimer();

                // Reset track bars
                _timerTrackBar.Value = _timerTrackBar.Minimum;
                _searchRadiusTrackBar.Value = _searchRadiusTrackBar.Minimum;
                // Reference: https://stackoverflow.com/questions/1819106/how-to-reset-the-trackbar-in-visual-c

                // Reset initial track bar values
                _timerTrackBarValue.Text = (_timerTrackBar.Value * 5).ToString() + " seconds";
                _searchRadiusTrackBarValue.Text = _searchRadiusTrackBar.Value.ToString() + "x police size";

                // Clear police from text box
                _policeNameTextBox.Text = " ";

                // Reset police position
                _policeDefaultX = 0;
                _policeDefaultY = 0;

                // Change "Make Prisoner Visible" back to unchecked
                _visiblePrisonerCheckBox.Checked = false;

                // Change "Extreme Mode" back to unchecked
                _extremeModeCheckBox.Checked = false;

                // Make prisoners not visible
                MakePrisonerVisible();

                // Combine images
                CombineImage();

            }
        }


        //##########################
        // Event handlers

        /// <summary>
        /// Event handler for when start button is clicked, should start the game and lock the controls on the right
        /// </summary>
        private void _startButton_Click(object sender, EventArgs e)
        {
            // If text box has been filled out and track bar values are not 0
            if (!string.IsNullOrWhiteSpace(_policeNameTextBox.Text) && _timerTrackBar.Value > 0 && _searchRadiusTrackBar.Value > 0)
            {
                // Show Game instructions
                MessageBox.Show("The object of the game is to capture the escaped prisoner using the arrow keys to move the policeman and the spacebar to try to capture the prisoner. If it is a large prisoner, you will need to capture them twice to win. A message box will appear if you catch the prisoner or run out of time. No further changes to the settings is allowed until the game is finished.", "Find the Escaped Prisoner");

                // Get police name from text box
                string policeName = _policeNameTextBox.Text;

                // Create new Police object
                _police = new Policeman(policeName);

                // Generate new Police image
                _policeImage = _police.DrawPoliceman();

                // Generate new Background image
                _background = GenerateBackground();

                // Generate prisoner and make visible/invisible based on checkbox
                GeneratePrisoner();
                MakePrisonerVisible();

                // Combine/refresh image
                _pictureBoxDisplay.Image = CombineImage();

                // Display background image and ensure it is stretched across the picture box
                _pictureBoxDisplay.BackgroundImageLayout = ImageLayout.Stretch;

                // Start the timer
                StartTimer();

                // Make Picture box the focus
                _pictureBoxDisplay.Focus();

                // Lock controls so that keyboard presses do not trigger changes
                _policeNameTextBox.Enabled = false;
                _timerTrackBar.Enabled = false;
                _searchRadiusTrackBar.Enabled = false;
                _startButton.Enabled = false;
                _visiblePrisonerCheckBox.Enabled = false;
                _extremeModeCheckBox.Enabled = false;
            }
            else
            {
                // Message box if police name is not filled out
                MessageBox.Show("Please enter police name.");
            }
        }

        /// <summary>
        /// Event handler for key events
        /// </summary>
        private void FindTheEscapedPrisonerForm_KeyUp(object sender, KeyEventArgs e)
        {

            // Constant distance for each movement
            const int moveStep = 20;

            // Set allowed keys
            var allowedKeys = new[] { Keys.Left, Keys.Right, Keys.Up, Keys.Down, Keys.Space };

            // If not one of allowed keys, return
            if (!allowedKeys.Contains(e.KeyCode))
            {
                return;
            }

            // Set conditions for each of the allowed keys
            switch (e.KeyCode)
            {
                case Keys.Left:
                    {
                        // Only move the police image left if there is 0 or more space from the left of the picture box - prevent police image from moving off the left border of the picture box
                        if (_policeDefaultX - moveStep >= 0)
                        {
                            _policeDefaultX -= moveStep;
                        }

                        // Check if check boxes have been checked while keys are being entered
                        MakePrisonerVisible();

                        // Redraw picture box to show policeman movement
                        _pictureBoxDisplay.Image = CombineImage();
                    }
                    break;

                case Keys.Right:
                    {
                        // Only move police image right if less than or equal to the width of the picture box - prevent police image from moving off the right border of the picture box
                        if (_policeDefaultX + _policeImage.Width + moveStep <= _pictureBoxDisplay.Width)
                        {
                            _policeDefaultX += moveStep;
                        }

                        // Check if check boxes have been checked while keys are being entered
                        MakePrisonerVisible();

                        // Redraw picture box to show policeman movement
                        _pictureBoxDisplay.Image = CombineImage();
                    }
                    break;

                case Keys.Up:
                    {
                        // Only move the police image up if there is 0 or more space from the top of the picture box - prevent police image from moving off the top border of the picture box
                        if (_policeDefaultY - moveStep >= 0)
                        {
                            _policeDefaultY -= moveStep;
                        }

                        // Check if check boxes have been checked while keys are being entered
                        MakePrisonerVisible();

                        // Redraw picture box to show policeman movement
                        _pictureBoxDisplay.Image = CombineImage();
                    }
                    break;

                case Keys.Down:
                    {
                        // Only move police image down if less than or equal to the height of the picture box - prevent police image from moving off the bottom border of the picture box
                        if (_policeDefaultY + _policeImage.Height + moveStep <= _pictureBoxDisplay.Height)
                        {
                            _policeDefaultY += moveStep;
                        }

                        // Check if check boxes have been checked while keys are being entered
                        MakePrisonerVisible();

                        // Redraw picture box to show policeman movement
                        _pictureBoxDisplay.Image = CombineImage();
                    }
                    break;
                case Keys.Space:
                    {
                        // Search for prisoner image and determine if within search radius

                        if (_isSmallPrisonerGenerated && _smallPrisonerImage.Tag is SmallPrisoner _smallPrisoner)
                        {
                            // If Small Prisoner is generated and police man's search radius intersects with Small Prisoner co-ordinates, make Small Prisoner visible and display Win message
                            if (IsPrisonerCaught(_smallPrisonerX, _smallPrisonerY))
                            {
                                _smallPrisoner.Visible = true;
                                // Redraw to show small prisoner image
                                _pictureBoxDisplay.Image = CombineImage();
                                Win();
                            }

                        }

                        if (!_isSmallPrisonerGenerated && _largePrisonerImage.Tag is LargePrisoner _largePrisoner)
                        {
                            // If Large Prisoner is generated and police man's search radius intersects with Large Prisoner co-ordinates
                            if (IsPrisonerCaught(_largePrisonerX, _largePrisonerY))
                            {
                                // Large Prisoner must be caught twice, add 1 to Count Capture
                                _largePrisoner.CountCapture();

                                // Check if Count Capture is 2, if yes, make Large Prisoner visible and display Win message
                                if (_largePrisoner.GetCaptureCount() == 2)
                                {
                                    _largePrisoner.Visible = true;
                                    // Redraw
                                    _pictureBoxDisplay.Image = CombineImage();
                                    Win();
                                }

                                // If Count Capture is 1, display message that Large Prisoner has escaped and change coordinates of Large Prisoner
                                else if (_largePrisoner.GetCaptureCount() == 1)
                                {
                                    MessageBox.Show("You have found the large prisoner once, however he has escaped... Find him again before the time is up to capture him!", "Large Prisoner Found!");
                                    GenerateRandomLargePrisonerLocation();
                                }

                            }
                        }

                    }
                    break;

            }

            // Reference: https://youtu.be/ejJ6NTcOhUU

        }

        /// <summary>
        /// Sets label to reflect timer track bar value
        /// </summary>
        private void _timerTrackBar_Scroll(object sender, EventArgs e)
        {
            _timerTrackBarValue.Text = (_timerTrackBar.Value * 5).ToString() + " seconds";
        }

        // Reference: https://youtu.be/xaInDs_UlME

        /// <summary>
        /// Ensure timer label is updated when track bar value is changed
        /// </summary>
        private void _timerTrackBar_ValueChanged(object sender, EventArgs e)
        {
            _timerTrackBar.ResetText();
        }

        // Reference: https://youtu.be/xaInDs_UlME


        /// <summary>
        /// Sets label to reflect search radius track bar value
        /// </summary>
        private void _searchRadiusTrackBar_Scroll(object sender, EventArgs e)
        {
            _searchRadiusTrackBarValue.Text = _searchRadiusTrackBar.Value.ToString() + "x police size";
        }

        // Reference: https://youtu.be/xaInDs_UlME

        /// <summary>
        /// Ensure search radius label is updated when track bar value is changed
        /// </summary>
        private void _searchRadiusTrackBar_ValueChanged(object sender, EventArgs e)
        {
            _searchRadiusTrackBar.ResetText();
        }

        // Reference: https://youtu.be/xaInDs_UlME


    }
}
