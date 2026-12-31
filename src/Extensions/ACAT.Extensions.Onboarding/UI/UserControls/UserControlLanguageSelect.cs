////////////////////////////////////////////////////////////////////////////
//
// Copyright 2013-2019; 2023 Intel Corporation
// SPDX-License-Identifier: Apache-2.0
//
////////////////////////////////////////////////////////////////////////////

using ACATResources;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using ACAT.Core.CoreInterfaces;

namespace ACAT.Extensions.Onboarding.UI.UserControls
{
    /// <summary>
    /// User control that allows the user to select the input switch
    /// </summary>
    public partial class UserControlLanguageSelect : UserControl, IOnboardingUserControl
    {
        public CultureInfo SelectedCulture { get; private set; } = CultureInfo.CurrentUICulture;
        private readonly IOnboardingWizard _wizard;
        private readonly IOnboardingExtension _onboardingExtension;
        private readonly String _stepId;
        public UserControlLanguageSelect(IOnboardingWizard wizard, IOnboardingExtension onboardingExtension, String stepId)
        {
            InitializeComponent();

            _wizard = wizard;
            _onboardingExtension = onboardingExtension;
            _stepId = stepId;

            List<CultureInfo> installedCultures = ResourceHelper.GetAvailableResourceCultures(Assembly.GetExecutingAssembly());

            foreach (CultureInfo culture in installedCultures)
            {
                int index = listBoxLanguages.Items.Add(new LanguageItem(culture.NativeName, culture));
                if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(culture.TwoLetterISOLanguageName))
                {
                    listBoxLanguages.SelectedIndex = index;
                }
            }

            listBoxLanguages.SelectedIndexChanged += listBoxLanguages_SelectedIndexChanged;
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

        public bool Initialize()
        {
            return true;
        }

        public void OnAdded()
        {
        }

        public bool OnPreAdd()
        {
            return true;
        }

        public void OnRemoved()
        {
            Dispose();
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

        private void listBoxLanguages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxLanguages.SelectedItem is LanguageItem selectedItem)
            {
                SelectedCulture = CultureInfo.CreateSpecificCulture(selectedItem.CultureInfo.Name);
                CultureInfo.CurrentUICulture = SelectedCulture;
                CultureInfo.CurrentCulture = SelectedCulture;
                label1.Text = StringResources.PleaseSelectYourLanguage;
                _wizard.SetButtonText(OnboardingButtonTypes.ButtonNext, StringResources.buttonNext);
                _wizard.SetButtonText(OnboardingButtonTypes.ButtonBack, StringResources.buttonBack);
                _wizard.SetButtonText(OnboardingButtonTypes.ButtonCancel, StringResources.buttonCancel);
            }
        }
    }

    public class LanguageItem
    {
        public LanguageItem(string name, CultureInfo info)
        {
            DisplayName = name;
            CultureInfo = info;
        }

        public CultureInfo CultureInfo { get; set; }
        public String DisplayName { get; set; }
        public override String ToString()
        {
            return DisplayName;
        }
    }
}