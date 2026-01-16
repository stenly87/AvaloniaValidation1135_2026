using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace AvaloniaValidationData;

public class RegistrationData : INotifyDataErrorInfo
{
    private string _username = "";

    [MinLength(10)]
    [MaxLength(100)]
    [RegularExpression("^[a-zA-Z0-9]+$")]
    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            Validate();
        }
    }

    Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();
    private bool _hasErrors;
    private string _password1 = "";
    private string _password2 = "";
    private string _email = "";

    private void Validate([CallerMemberName] string prop = null)
    {
        if (string.IsNullOrEmpty(prop))
            return;

        _errors[prop] = new List<string>();
        switch (prop)
        {
            case "Username":
                if (string.IsNullOrEmpty(Username))
                {
                    _errors[prop].Add("Username is required");
                }
                else if (Username.Contains("admin"))
                {
                    _errors[prop].Add("Username contains restricted word");
                }

                break;
            case "Password2":
                if (Password1 != Password2)
                {
                    _errors[prop].Add("Passwords do not match");
                }

                break;
            case "Email":
                if (!Regex.IsMatch(Email,
                        "^[-a-z0-9!#$%&'*+/=?^_`{|}~]+(\\.[-a-z0-9!#$%&'*+/=?^_`{|}~]+)*@([a-z0-9]([-a-z0-9]{0,61}[a-z0-9])?\\.)*(aero|arpa|asia|biz|cat|com|coop|edu|gov|info|int|jobs|mil|mobi|museum|name|net|org|pro|tel|travel|[a-z][a-z])$"))
                    _errors[prop].Add("Email is invalid");

                break;
        }

        HasErrors = _errors.Any(s => s.Value.Any());
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(prop));
    }

    public string Password1
    {
        get => _password1;
        set
        {
            _password1 = value;
            Validate();
        }
    }

    public string Password2
    {
        get => _password2;
        set
        {
            _password2 = value;
            Validate();
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            Validate();
        }
    }

    public IEnumerable GetErrors(string? propertyName)
    {
        _errors.TryGetValue(propertyName, out List<string> errors);

        return errors;
    }

    public bool HasErrors { get; set; }

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
}