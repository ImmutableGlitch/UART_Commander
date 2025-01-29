using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using STM32_UART_Command_Parser.Commands;

namespace STM32_UART_Command_Parser.Profiles
{
    class ProfileManager : IDataObserver
    {
        private BaseProfile _currentProfile;

        public List<BaseProfile> ProfileList = new List<BaseProfile>();

        public ProfileManager(BaseProfile initialProfile = null)
        {
            // Use DataLoggerProfile as default if no initial profile given
            _currentProfile = initialProfile ?? new DataLoggerProfile("Default");
            ProfileList.Add(_currentProfile);
        }

        public void SwitchProfile(BaseProfile newProfile)
        {
            _currentProfile = newProfile;
        }

        public void LoadProfiles()
        {
            //Console.WriteLine($"Loaded profile: {profileElement.FirstAttribute.Value}");

            var loadedProfiles = ReadXmlIntoDictionary("profiles.xml");

            foreach (var profile in loadedProfiles)
            {
                Console.WriteLine($"Loading profile: {profile}");
                
                BaseProfile p = new CommandProfile(profile.Key);
                p.CommandMapping = new Dictionary<string, ICommand>();

                foreach (var keyValuePair in profile.Value)
                {
                    p.CommandMapping.Add(keyValuePair.Key, ParseCommandString(keyValuePair.Value));
                }

                ProfileList.Add(p);
            }
        }

        public Dictionary<string, Dictionary<string, string>> ReadXmlIntoDictionary(string filePath)
        {
            // Load the XML document
            var xmlDoc = XDocument.Load(filePath);

            //Parse the document into a dictionary of profiles which each have their own dictionary of key/value pairs
            var profiles = xmlDoc.Descendants("profile")
                .ToDictionary(profile => (string)profile.Attribute("name"), //Profile name
                profile => profile.Elements("key").ToDictionary(key => (string)key.Attribute("name"), key => (string)key)); //key/value pairs

            return profiles;
        }

        private ICommand ParseCommandString(string cmdString)
        {
            ICommand c = new CommandPrint(); // use print command as default

            try
            {
                if (!string.IsNullOrWhiteSpace(cmdString))
                {
                    var length = cmdString.Length;
                    var spaceIndex = cmdString.IndexOf(' ');

                    if (spaceIndex > 0)
                    {
                        var cType = cmdString.Substring(0, spaceIndex);
                        var cText = cmdString.Substring(spaceIndex + 1, (length - 1) - spaceIndex);
                        if (string.IsNullOrWhiteSpace(cText)) cText = null;


                        switch (cType.ToUpper())
                        {
                            case "PRINT":
                                c = new CommandPrint(cText);
                                break;
                            case "MSGBOX":
                                c = new CommandMsgBox(cText);
                                break;
                            case "LAUNCH":
                                c = new CommandLaunch(new string[] { cText });
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception)
            {

                Console.WriteLine($"Error when parsing command: {cmdString}");
            }

            return c;
        }

        public void OnDataReceived(string data)
        {
            if (data.StartsWith("PROFILE="))
            {
                SwitchProfile(ProfileList.Find(x => x.Name == data.Substring(8)));
            }
            else _currentProfile.OnDataReceived(data);
        }
    }
}
