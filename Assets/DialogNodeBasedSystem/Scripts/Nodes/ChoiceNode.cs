using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Choice Node", fileName = "New Choice Node")]
    public class ChoiceNode : Node
    {
        [SerializeField] private int amountOfConditions = 1;
        private const int maxAmountOfConditions = 10;

        public Dictionary<string, List<int>> conditions = new ();
        public string[] conditionNames = new string[maxAmountOfConditions];
        public string[] conditionValues = new string[maxAmountOfConditions];

        public SentenceNode parentSentenceNode;
        public Node positiveResultChildNode;
        public Node negativeResultChildNode;

        private const float labelFieldSpace = 18f;
        
        private const float conditionNameWidth = 120f;
        private const float conditionValueWidth = 30f;
        private const float conditionNodeHeight = 115f;

        private const float rowSpace = 3f;

        private float currentConditionNodeHeight = 115f + rowSpace;
        private float additionalConditionNodeHeight = 26f + rowSpace;
        
        private const string newConditionName = "Condition";

        public override LineConnectionColorsData ConnectionColors => new(Color.white, Color.green, Color.red);
        public override void CopyValues(Node target)
        {
            if (target is not ChoiceNode choiceNode)
                return;
            
            choiceNode.amountOfConditions = amountOfConditions;
            Array.Copy(conditionNames, choiceNode.conditionNames, conditionNames.Length);
            Array.Copy(conditionValues, choiceNode.conditionValues, conditionValues.Length);
        }

        private void PrepareArray(string[] array, string defaultValue)
        {
            for(var i = 0; i < array.Length; i++)
                array[i] = defaultValue;
        }
        
        public void PrepareDictionary()
        {
            conditions = new Dictionary<string, List<int>>();

            for (var i = 0; i < amountOfConditions; i++)
            {
                if (!int.TryParse(conditionValues[i], out var value))
                    value = 0;

                if (conditions.ContainsKey(conditionNames[i]))
                {
                    conditions[conditionNames[i]].Add(value);
                }
                else
                {
                    conditions.Add(conditionNames[i], new List<int> { value });
                }
            }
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
            
            PrepareArray(conditionNames, newConditionName);
            PrepareArray(conditionValues, "0");

            CalculateAmountOfConditions();

            (positiveResultChildNode, negativeResultChildNode) = (null, null);
        }

        public override void SaveNode()
        {
            ChildNodes = new List<Node>() { positiveResultChildNode, negativeResultChildNode };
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
            if(amountOfConditions > 1)
                height += 10f;
            
            rect.size = new Vector2(conditionNameWidth + conditionValueWidth + 3 * labelFieldSpace, height);

            GUILayout.BeginArea(rect, nodeStyle);
            EditorGUILayout.LabelField("Choice Node", labelStyle);

            for (var i = 0; i < amountOfConditions; i++)
            {
                DrawConditionLine(i);
                EditorGUILayout.Space(rowSpace);
            }
            
            EditorGUILayout.Space();

            DrawConditionNodeButtons();
            
            RecalculateChildNodesOrder();

            GUILayout.EndArea();
        }

        /// <summary>
        /// Determines the number of answers depending on answers list count
        /// </summary>
        public void CalculateAmountOfConditions()
        {
            if (conditions.Count == 0)
            {
                conditions = new Dictionary<string, List<int>> { {newConditionName + " 1", new List<int>() {0} } };
            }
            
            amountOfConditions = conditions.Count;
        }

        /// <summary>
        /// Draw answer line
        /// </summary>
        /// <param name="answerNumber"></param>
        private void DrawConditionLine(int answerNumber)
        {
            EditorGUILayout.BeginHorizontal();
            
            conditionNames[answerNumber] = EditorGUILayout.TextField($"{conditionNames[answerNumber]}", 
                GUILayout.Width(conditionNameWidth));
            
            EditorGUILayout.Space(labelFieldSpace / 2);
            
            var text = EditorGUILayout.TextField(
                conditionValues[answerNumber], GUILayout.Width(conditionValueWidth));
            text = Regex.Replace(text, @"[^0-9]", "");

            conditionValues[answerNumber] = text;
            
            EditorGUILayout.EndHorizontal();
        }

        private void DrawConditionNodeButtons()
        {
            if (amountOfConditions < maxAmountOfConditions && GUILayout.Button("Add condition"))
            {
                IncreaseAmountOfConditions();
            }

            if (amountOfConditions > 1 && GUILayout.Button("Remove condition"))
            {
                DecreaseAmountOfConditions();
            }
        }

        /// <summary>
        /// Increase amount of answers and node height
        /// </summary>
        private void IncreaseAmountOfConditions()
        {
            amountOfConditions++;

            currentConditionNodeHeight += additionalConditionNodeHeight;
        }
        
        /// <summary>
        /// Decrease amount of answers and node height 
        /// </summary>
        private void DecreaseAmountOfConditions()
        {
            if (amountOfConditions == 1)
            {
                return;
            }

            amountOfConditions--;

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
                if(positiveResultChildNode == null)
                {
                    positiveResultChildNode = nodeToAdd;
                }
                else
                {
                    negativeResultChildNode = nodeToAdd;
                }

                RecalculateChildNodesOrder();

                return true;
            }

            return false;
        }

        private void RecalculateChildNodesOrder()
        {
            ChildNodes = new List<Node>();
            
            if(positiveResultChildNode != null)
                ChildNodes.Add(positiveResultChildNode);
            
            if(negativeResultChildNode != null)
                ChildNodes.Add(negativeResultChildNode);
            
            ChildNodes.Sort((n1, n2) => (int)(n1.rect.y - n2.rect.y));
        }

        /// <summary>
        /// Calculate answer node height based on amount of answers
        /// </summary>
        public void CalculateAnswerNodeHeight()
        {
            currentConditionNodeHeight = conditionNodeHeight;

            for (int i = 0; i < amountOfConditions - 1; i++)
            {
                currentConditionNodeHeight += additionalConditionNodeHeight;
            }
        }

        private bool IsCanAddToChildConnectedNode(Node sentenceNodeToAdd)
        {
            return sentenceNodeToAdd != this
                && (positiveResultChildNode == null || negativeResultChildNode == null)
                && !sentenceNodeToAdd.ChildNodes.Contains(this);
        }

        public override void RemoveChildConnections()
        {
            base.RemoveChildConnections();
            
            positiveResultChildNode = null;
            negativeResultChildNode = null;
        }
#endif
    }
}
