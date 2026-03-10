using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text;
using CommunityToolkit.Mvvm;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.CommunityToolkit
{
    /*
    // String validation
    [Required]                                    // Must have a value
    [StringLength(100)]                           // Max length
    [StringLength(100, MinimumLength = 3)]        // Min and max length
    [MinLength(3)]                                // Minimum length only
    [MaxLength(100)]                              // Maximum length only

    // Numeric validation
    [Range(0, 100)]                               // Value must be between 0-100
    [Range(typeof(decimal), "0.0", "999.99")]     // For decimal ranges

    // Pattern matching
    [RegularExpression(@"^[a-zA-Z]+$")]          // Must match regex pattern
    [Phone]                                       // Valid phone number format
    [EmailAddress]                                // Valid email format
    [Url]                                         // Valid URL format

    // Comparison
    [Compare("OtherProperty")]                    // Must match another property

    // Credit card
    [CreditCard]                                  // Valid credit card number

    // File extensions
    [FileExtensions(Extensions = "png,jpg,jpeg")] // Valid file extensions

    // Custom error messages
    [Required(ErrorMessage = "This field is required")]
    [StringLength(100, ErrorMessage = "Must be {1}-{2} characters", MinimumLength = 3)]

    */


    public partial class MainViewModel : ObservableValidator
    {
        public MainViewModel()
        {
            PropertyChanged += (s, e) =>
            {
                ValidateAllProperties();
                ContinueCommand.NotifyCanExecuteChanged();
            };

            ValidateAllProperties(); // Initial validation
        }
        #region Text Fields
        [ObservableProperty]
        [Required]
        private string _requiredText = string.Empty;

        [ObservableProperty]
        private string _normalText = string.Empty;

        [ObservableProperty]
        [EmailAddress]
        private string _emailValidated = string.Empty;

        [ObservableProperty]
        [StringLength(100, MinimumLength = 3)]
        private string _sizedText = string.Empty;
        #endregion

        #region Number Fields
        [ObservableProperty]
        [Required]
        private string _requiredNumber = string.Empty;

        [ObservableProperty]
        [Range(1, 100)]
        private string _rangedNumber = string.Empty;

        #endregion
        private bool CanSubmit() => !HasErrors;



        [RelayCommand(CanExecute = nameof(CanSubmit))]
        private void Continue()
        {
            Debug.WriteLine("Continued");
        }


    }
}
