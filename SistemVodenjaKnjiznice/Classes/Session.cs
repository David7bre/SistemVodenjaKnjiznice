using System;
using System.ComponentModel;

namespace SistemVodenjaKnjiznice.Classes
{
    internal enum Role
    {
        [Description("Gost")]
        Guest,

        [Description("Knjižničar")]
        Librarian
    }

    internal static class Session
    {
        public static User CurrentUser { get; private set; }
        public static Role? CurrentRole { get; private set; }

        private static SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter clanAdapter =
            new SistemVodenjaKnjizniceDataSetTableAdapters.ClanTableAdapter();

        private static SistemVodenjaKnjizniceDataSetTableAdapters.ZaposleniTableAdapter zaposleniAdapter =
            new SistemVodenjaKnjizniceDataSetTableAdapters.ZaposleniTableAdapter();

        public static bool Login(Role role, string username, string password)
        {
            try
            {
                if (role == Role.Guest)
                {
                    var table = clanAdapter.GetDataByUsernameAndPassword(username, password);

                    if (table.Count == 0)
                    {
                        Logger.Log("Guest login failed - invalid credentials.");
                        return false;
                    }

                    var row = table[0];

                    CurrentUser = new Guest
                    {
                        UserID = row.clanID,
                        Username = row.uporabniskoIme,
                        FirstName = row.ime,
                        LastName = row.priimek,
                        Email = row.email,
                        Phone = row.telefon
                    };

                    CurrentRole = Role.Guest;

                    Logger.Log("Guest login successful.");
                    return true;
                }
                else
                {
                    var table = zaposleniAdapter.GetDataByUsernameAndPassword(username, password);

                    if (table.Count == 0)
                    {
                        Logger.Log("Librarian login failed - invalid credentials.");
                        return false;
                    }

                    var row = table[0];

                    CurrentUser = new Librarian
                    {
                        UserID = row.zaposleniID,
                        Username = row.uporabniskoIme,
                        FirstName = row.ime,
                        LastName = row.priimek,
                        RoleName = row.vloga
                    };

                    CurrentRole = Role.Librarian;

                    Logger.Log("Librarian login successful.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Login error: {ex.Message}");
                return false;
            }
        }

        public static bool RegisterGuest(string firstName, string lastName, string email, string phone, string username, string password)
        {
            try
            {
                int result = clanAdapter.Insert(
                    ime: firstName,
                    priimek: lastName,
                    email: email,
                    telefon: phone,
                    datumVpisa: DateTime.Now,
                    status: "Active",
                    uporabniskoIme: username,
                    geslo: password
                );

                if (result > 0)
                {
                    Logger.Log("Guest registration successful.");
                    return true;
                }

                Logger.Error("Guest registration failed - no rows inserted.");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error($"Registration error: {ex.Message}");
                return false;
            }
        }

        public static void Logout()
        {
            Logger.Log("User logged out.");
            CurrentUser = null;
            CurrentRole = null;
        }

        public static bool IsLoggedIn => CurrentUser != null;
    }
}