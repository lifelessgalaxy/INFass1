using System;
using System.ComponentModel.DataAnnotations;

namespace INFass1.Models
{
    public class RegisterViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "Email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Password must be at least {2} characters.", MinimumLength = 6)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string ToInsertSqlQuery()
        {
            string[] fields =
            {
                "FullName",
                "Email",
                "Password",
                "ConfirmPassword"
            };

            object[] values =
            {
                FullName,
                Email,
                Password,
                ConfirmPassword
            };

            return ToInsertSqlQuery("Users", fields, values);
        }

        public static string ToInsertSqlQuery(string tableName, string[] fields, object[] values)
        {
            if (fields == null || values == null || fields.Length != values.Length)
            {
                throw new ArgumentException("Fields and values must match.");
            }

            string columns = "";
            string vals = "";

            for (int i = 0; i < fields.Length; i++)
            {
                columns += fields[i];

                if (values[i] == null)
                {
                    vals += "NULL";
                }
                else
                {
                    vals += "'" + values[i].ToString().Replace("'", "''") + "'";
                }

                if (i < fields.Length - 1)
                {
                    columns += ", ";
                    vals += ", ";
                }
            }

            return "INSERT INTO " + tableName + " (" + columns + ") VALUES (" + vals + ");";
        }

        // Update by primary key (Id)
        public string ToUpdateSqlQuery()
        {
            return ToUpdateSqlQuery("Id", Id);
        }

        public string ToUpdateSqlQuery(string whereField, object whereValue)
        {
            string[] fields =
            {
                "FullName",
                "Email",
                "Password",
                "ConfirmPassword"
            };

            object[] values =
            {
                FullName,
                Email,
                Password,
                ConfirmPassword
            };

            return ToUpdateSqlQuery("Users", fields, values, whereField, whereValue);
        }

        public static string ToUpdateSqlQuery(string tableName, string[] fields, object[] values, string whereField, object whereValue)
        {
            if (fields == null || values == null || fields.Length != values.Length)
            {
                throw new ArgumentException("Fields and values must match.");
            }

            string setClause = "";

            for (int i = 0; i < fields.Length; i++)
            {
                setClause += fields[i] + " = ";

                if (values[i] == null)
                {
                    setClause += "NULL";
                }
                else
                {
                    setClause += "'" + values[i].ToString().Replace("'", "''") + "'";
                }

                if (i < fields.Length - 1)
                {
                    setClause += ", ";
                }
            }

            string whereClause = "";

            if (whereValue == null)
            {
                whereClause = whereField + " IS NULL";
            }
            else
            {
                whereClause = whereField + " = '" + whereValue.ToString().Replace("'", "''") + "'";
            }

            return "UPDATE " + tableName + " SET " + setClause + " WHERE " + whereClause + ";";
        }
    }
}
