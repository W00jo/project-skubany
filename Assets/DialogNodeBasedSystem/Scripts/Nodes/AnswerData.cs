using System;
using cherrydev;

[Serializable]
public class AnswerData
{
    public string answer;
    public bool showOnCondition;
    public string conditionName;
    public int conditionValue;
    public ComparisonType comparisonType;
}
