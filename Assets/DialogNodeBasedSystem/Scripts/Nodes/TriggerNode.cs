using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Trigger Node", fileName = "New Trigger Node")]
    public class TriggerNode : Node
    {
        [SerializeField] private int amountOfParameters = 1;
        private const int maxAmountOfParameters = 10;

        public bool toMainMission = true;
        public string sideMissionName;
        public TriggerData[] triggerDates = new TriggerData[maxAmountOfParameters];

        public SentenceNode parentSentenceNode;

        private const float labelFieldSpace = 18f;
        
        private const float conditionNameWidth = 120f;
        private const float conditionValueWidth = 40f;
        private const float conditionNodeHeight = 115f;

        private const float rowSpace = 3f;

        private float currentConditionNodeHeight = 120f + rowSpace;
        private float additionalConditionNodeHeight = 20f + rowSpace;
        
        private const string newConditionName = "Parameters";

        public int AmountOfParameters => amountOfParameters;

        public override LineConnectionColorsData ConnectionColors => new(Color.white);

        public override void CopyValues(Node target)
        {
            if (target is not TriggerNode setNode)
                return;
            
            setNode.amountOfParameters = amountOfParameters;
            Array.Copy(triggerDates, setNode.triggerDates, triggerDates.Length);
        }

        private void PrepareArray<T>(T[] array, T defaultValue)
        {
            for(var i = 0; i < array.Length; i++)
                array[i] = defaultValue;
        }

#if UNITY_EDITOR

        /// <summary>
        /// Answer node initialisation method
        /// </summary>
        /// <param name="rect"></param>
        /// <param name="nodeName"></param>
        /// <param name="nodeGraph"></param>
        public override void Initialise(Rect rect, string nodeName, DialogNodeGraph nodeGraph)
        {
            base.Initialise(rect, nodeName, nodeGraph);

            PrepareArray(triggerDates, new TriggerData());
        }

        public override void SaveNode()
        {
        }

        /// <summary>
        /// Draw Answer Node method
        /// </summary>
        /// <param name = "nodeStyle" ></ param >
        /// < param name="labelStyle"></param>
        public override void Draw(GUIStyle nodeStyle, GUIStyle labelStyle)
        {
            base.Draw(nodeStyle, labelStyle);

            var height = currentConditionNodeHeight;
            if(amountOfParameters > 1)
                height += 20f;
            
            rect.size = new Vector2(conditionNameWidth + conditionValueWidth * 2 + 4 * labelFieldSpace, height);

            GUILayout.BeginArea(rect, nodeStyle);
            EditorGUILayout.LabelField("Trigger Node", labelStyle);

            GUILayout.BeginHorizontal();
                GUILayout.Label("To main mission: ");
                if (GUILayout.Button(toMainMission ? "Yes" : "No"))
                {
                    toMainMission = !toMainMission;
                    if (toMainMission)
                        currentConditionNodeHeight -= 20f;
                    else
                        currentConditionNodeHeight += 20f;
                }
            GUILayout.EndHorizontal();
            
            if(!toMainMission)
            {
                sideMissionName = EditorGUILayout.TextField("Mission Name", sideMissionName);
            }

            for (var i = 0; i < amountOfParameters; i++)
            {
                DrawTriggerLine(i);
                EditorGUILayout.Space(rowSpace);
            }
            
            EditorGUILayout.Space();

            DrawConditionNodeButtons();
            
            GUILayout.EndArea();
        }

        /// <summary>
        /// Draw answer line
        /// </summary>
        /// <param name="answerNumber"></param>
        private void DrawTriggerLine(int answerNumber)
        {
            EditorGUILayout.BeginHorizontal();
            
            triggerDates[answerNumber].triggerName = EditorGUILayout.TextField($"{triggerDates[answerNumber].triggerName}", 
                GUILayout.Width(conditionNameWidth));
            
            EditorGUILayout.Space(labelFieldSpace / 3);

            var buttonName = triggerDates[answerNumber].triggerType == AddType.Add ? "Add" : "Set";

            if (GUILayout.Button(buttonName, GUILayout.Width(conditionValueWidth)))
            {
                if (triggerDates[answerNumber].triggerType == AddType.Add)
                    triggerDates[answerNumber].triggerType = AddType.Set;
                else
                {
                    triggerDates[answerNumber].triggerType = AddType.Add;
                }
            }
            
            EditorGUILayout.Space(labelFieldSpace / 3);
            
            triggerDates[answerNumber].triggerValue = EditorGUILayout.IntField(
                triggerDates[answerNumber].triggerValue, GUILayout.Width(conditionValueWidth));

            EditorGUILayout.EndHorizontal();
        }

        private void DrawConditionNodeButtons()
        {
            if (amountOfParameters < maxAmountOfParameters && GUILayout.Button("Add parameter"))
            {
                IncreaseAmountOfParameters();
            }

            if (amountOfParameters > 1 && GUILayout.Button("Remove parameter"))
            {
                DecreaseAmountOfParameters();
            }
        }

        /// <summary>
        /// Increase amount of answers and node height
        /// </summary>
        private void IncreaseAmountOfParameters()
        {
            amountOfParameters++;

            currentConditionNodeHeight += additionalConditionNodeHeight;
        }
        
        /// <summary>
        /// Decrease amount of answers and node height 
        /// </summary>
        private void DecreaseAmountOfParameters()
        {
            if (amountOfParameters == 1)
            {
                return;
            }

            amountOfParameters--;

            currentConditionNodeHeight -= additionalConditionNodeHeight;
        }

        /// <summary>
        /// Adding nodeToAdd Node to the parentSentenceNode field
        /// </summary>
        /// <param name="nodeToAdd"></param>
        /// <returns></returns>
        public override bool AddToParentConnectedNode(Node nodeToAdd)
        {
            if (nodeToAdd.GetType() == typeof(SentenceNode))
            {
                parentSentenceNode = (SentenceNode)nodeToAdd;

                return true;
            }

            return false;
        }

        /// <summary>
        /// Adding nodeToAdd Node to the childSentenceNodes array
        /// </summary>
        /// <param name="nodeToAdd"></param>
        /// <returns></returns>
        public override bool AddToChildConnectedNode(Node nodeToAdd)
        {
            if (IsCanAddToChildConnectedNode(nodeToAdd))
            {
                ChildNodes = new List<Node>() { nodeToAdd };

                return true;
            }

            return false;
        }

        /// <summary>
        /// Calculate answer node height based on amount of answers
        /// </summary>
        public void CalculateAnswerNodeHeight()
        {
            currentConditionNodeHeight = conditionNodeHeight;

            for (int i = 0; i < amountOfParameters - 1; i++)
            {
                currentConditionNodeHeight += additionalConditionNodeHeight;
            }
        }

        private bool IsCanAddToChildConnectedNode(Node nodeToAdd)
        {
            return nodeToAdd != this
                   && !nodeToAdd.ChildNodes.Contains(this)
                   && nodeToAdd is not SetNode;
        }

#endif
    }
}
