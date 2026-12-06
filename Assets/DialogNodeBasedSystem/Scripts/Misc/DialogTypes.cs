using System;

namespace cherrydev
{
    public enum ComparisonType
    {
        Equal = 0,
        NotEqual = 1,
        LessThan = 2,
        GreaterThan = 3,
        EqualGreaterThan = 4,
        EqualLessThan = 5,
    }

    public enum AddType
    {
        Add = 0,
        Set = 1
    }

    [Serializable]
    public struct TriggerData
    {
        public string triggerName;
        public AddType triggerType;
        public int triggerValue;
    }

    [Serializable]
    public struct DialogTriggerEvent
    {
        public bool toMainMission;
        public string groupName;
        public TriggerData triggerData;

        public DialogTriggerEvent(bool toMainMission, string groupName, TriggerData triggerData)
        {
            this.toMainMission = toMainMission;
            this.groupName = groupName;
            this.triggerData = triggerData;
        }
    }
}
