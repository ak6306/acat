////////////////////////////////////////////////////////////////////////////
//
// Copyright 2013-2019; 2023 Intel Corporation
// SPDX-License-Identifier: Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

using ACAT.Core.CoreInterfaces;
using ACAT.Core.Utility;
using ACAT.Extension;
using ACATResources;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ACAT.Extensions.Onboarding.UI.UserControls
{
    /// <summary>
    /// User control that displays the Welcome screen
    /// </summary>
    public partial class UserControlWelcome : UserControl, IOnboardingUserControl
    {
        private readonly IOnboardingExtension _onboardingExtension;
        private readonly String _stepId;
        private int _timeLeft = 5;
        private Timer _timer;
        private readonly IOnboardingWizard _wizard;

        internal bool AllowAutoStart { get; set; }

        public UserControlWelcome(IOnboardingWizard wizard, IOnboardingExtension onboardingExtension, String stepId)
        {
            InitializeComponent();

            _wizard = wizard;
            _onboardingExtension = onboardingExtension;
            _stepId = stepId;
        }

        public IOnboardingExtension OnboardingExtension
        {
            get
            {
                return _onboardingExtension;
            }
        }

        public String StepId
        {
            get
            {
                return _stepId;
            }
        }

        public UserControl GetUserControl()
        {
            return this;
        }

        public bool Initialize()
        {
            if (AllowAutoStart && Common.AppPreferences.OnboardingComplete)
            {
                labelBlurb.Text = StringResources.clickOnConfigure;

                updateCountdown();

                Font font = buttonConfigure.Font;
                buttonConfigure.Font = new Font(font.FontFamily, font.Size, FontStyle.Underline, GraphicsUnit.Point, 0); ;

                _timer = new Timer
                {
                    Interval = 1000
                };
                _timer.Tick += _timer_Tick;
            }
            else
            {
                labelBlurb.Text = $"\r\n{StringResources.WelcomeBlurb}\r\n\r\n{StringResources.clickOnConfigure}";
                buttonConfigure.BackColor = System.Drawing.Color.FromArgb(255, 170, 0);
                buttonConfigure.ForeColor = System.Drawing.Color.Black;
            }

            return true;
        }

        public void OnAdded()
        {
            _wizard.SetButtonVisible(OnboardingButtonTypes.ButtonBack, false);
            _wizard.SetButtonVisible(OnboardingButtonTypes.ButtonNext, false);

            _timer?.Start();
        }

        public bool OnPreAdd()
        {
            return true;
        }

        public void OnRemoved()
        {
            _timer?.Dispose();
        }

        public bool QueryCancelOnboarding()
        {
            return true;
        }

        public bool QueryGoToNextStep()
        {
            return true;
        }

        public bool QueryGoToPrevStep()
        {
            return true;
        }

        public void updateCountdown()
        {
            string countdown = string.Format(_timeLeft > 1 ? StringResources.CountdownSeconds : StringResources.CountdownSecond, _timeLeft);
            var prompt = StringResources.startPrompt.Replace("xxx", countdown);

            Windows.SetText(labelCountdown, "\r\n\r\n" + prompt);
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            updateCountdown();

            if (_timeLeft <= 0)
            {
                _timer.Stop();
                _wizard.Quit(_onboardingExtension, Reason.OnboardingComplete, false);
            }
        }

        private void buttonConfigure_Click(object sender, EventArgs e)
        {
            _timer?.Stop();

            _wizard.GotoNext(_onboardingExtension);
        }
    }
}