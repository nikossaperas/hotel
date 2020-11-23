using System;
using System.Collections.Generic;

namespace Framework.Models
{
    [Serializable]
    public class House
    {
        public string Name { get; set; }
        public String GeneralDescription { get; set; }
        public String TheSpace { get; set; }
        public String GuestAccess { get; set; }
        public Ammentities Ammentities { get; set; }
        public Ammentities SleepigArrangments { get; set; }
        public Ammentities HouseAccessibility { get; set; }
        public String Neighborhood { get; set; }
        public String GettingAround { get; set; }
        public List<String> Images { get; set; }
    }

    [Serializable]
    public class Section
    {
        public String Title { get; set; }
        public String Text { get; set; }

        public bool OnDisplay { get; set; }
    }

    [Serializable]
    public class Group
    {
        public string Title { get; set; }
        public List<Section> Sections { get; set; }
    }

    [Serializable]
    public class Ammentities
    {
        public List<Group> Groups { get; set; }
    }

    public enum FlatAmenityType
    {
        GroupHeader,
        GroupItem
    }

    public class FlatAmenity
    {
        public FlatAmenityType Type { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
    }
}
