using System.Xml.Linq;
using Verse;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Xml.XPath;

namespace MSModSettings
{
    public class MoosesianRaceSettings : ModSettings
    {
        public bool NSFWTextureEnabled = false;
        private string xmlFilePath = "Mods/Moosesian Race/1.5/Defs/ThingDefs_Races/GeneralRaceSetting.xml";

        /// The part that writes our settings to file. Note that saving is by ref.
        public override void ExposeData()
        {
            Scribe_Values.Look(ref NSFWTextureEnabled, "NSFWTextureEnabled", false);
            base.ExposeData();
        }

        // This method will edit the XML file based on NSFWTextureEnabled value.
        public void UpdateXML()
        {
            if (File.Exists(xmlFilePath))
            {
                XDocument xmlDoc = XDocument.Load(xmlFilePath);

                // Find the <body> element: xmlDoc.Descendants("body").FirstOrDefault();
                XElement XMLPathElement_Default = xmlDoc.XPathSelectElement("Defs/AlienRace.ThingDef_AlienRace[@ParentName='BasePawn']/alienRace/graphicPaths/body/path");
                XElement XMLPathElement_Baby = xmlDoc.XPathSelectElement("Defs/AlienRace.ThingDef_AlienRace[@ParentName='BasePawn']/alienRace/graphicPaths/body/extendedGraphics/Age[@For='MoosesianBaby']");
                XElement XMLPathElement_Child = xmlDoc.XPathSelectElement("Defs/AlienRace.ThingDef_AlienRace[@ParentName='BasePawn']/alienRace/graphicPaths/body/extendedGraphics/Age[@For='HumanlikeChild']");
                XElement XMLPathElement_PreTeen = xmlDoc.XPathSelectElement("Defs/AlienRace.ThingDef_AlienRace[@ParentName='BasePawn']/alienRace/graphicPaths/body/extendedGraphics/Age[@For='MoosesianPreTeenager']");
                XElement XMLPathElement_Mutant = xmlDoc.XPathSelectElement("Defs/AlienRace.ThingDef_AlienRace[@ParentName='BasePawn']/alienRace/graphicPaths/body/extendedGraphics/Mutant");
                if (XMLPathElement_Default != null)
                {
                    // Modify the folder path based on the setting.
                    {
                        string basePath = NSFWTextureEnabled ? "Moosesian/Bodies/Naked" : "Moosesian/BodiesSFW/Naked";

                        XMLPathElement_Default.Value = $"{basePath}_Female";
                        XMLPathElement_Baby.SetValue($"{basePath}_Child");
                        XMLPathElement_Child.SetValue($"{basePath}_Child");
                        XMLPathElement_PreTeen.SetValue($"{basePath}_Child");
                        XMLPathElement_Mutant.SetValue($"{basePath}_Female");

                        xmlDoc.Save(xmlFilePath);
                    }

                    // Save the changes back to the file.
                    xmlDoc.Save(xmlFilePath);
                }
                else
                {
                    Log.Warning("XML element 'XMLPath' not found in the document.");
                }
            }
            else
            {
                Log.Warning($"The file {xmlFilePath} does not exist.");
            }
        }
    }

    public class MoosesianRaceMod : Mod
    {
        /// A reference to our settings.
        public static MoosesianRaceSettings settings;

        /// <summary>
        /// A mandatory constructor which resolves the reference to our settings.
        /// </summary>
        /// <param name="content"></param>
        public MoosesianRaceMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<MoosesianRaceSettings>();
        }

        /// <summary>
        /// The (optional) GUI part to set your settings.
        /// </summary>
        /// <param name="inRect">A Unity Rect with the size of the settings window.</param>
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            // Add a checkbox for the SFWBodyBool setting
            listingStandard.CheckboxLabeled("MS_BodyTextureSelected".Translate(), ref settings.NSFWTextureEnabled, "MS_BodyTextureToolTip".Translate());
            listingStandard.End();
            base.DoSettingsWindowContents(inRect);

            // After settings are updated, update the XML file
            settings.UpdateXML();
        }

        ///Return (translated) title of the Mod Setting.
        public override string SettingsCategory()
        {
            return "MS_ModSettingsTitle".Translate();
        }
    }
}