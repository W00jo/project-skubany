using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Set Node", fileName = "New Set Node")]
    public class SetNode : Node
    {
        [SerializeField] private int amountOfParameters = 1;
        private const int maxAmountOfParameters = 10;

        public string[] conditionNames = new string[maxAmountOfParameters];
        public int[] conditionValues = new int[maxAmountOfParameters];

        public SentenceNode parentSentenceNode;

        private const float labelFieldSpace = 18f;
        
        private const float conditionNameWidth = 120f;
        private const float conditionValueWidth = 30f;
        private const float conditionNodeHeight = 115f;

        private const float rowSpace = 3f;

        private float currentConditionNodeHeight = 115f + rowSpace;
        private float additionalConditionNodeHeight = 26f + rowSpace;
        
        private const string newConditionName = "Parameters";

        public int AmountOfParameters => amountOfParameters;

        public override LineConnectionColorsData ConnectionColors => new(Color.white);

        public override void CopyValues(Node target)
        {
            if (target is not SetNode setNode)
                return;
            
            setNode.amountOfParameters = amountOfParameters;
            Array.Copy(conditionNames, setNode.conditionNames, conditionNames.Length);
            Array.Copy(conditionValues, setNode.conditionValues, conditionValues.Length);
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

            if (conditionNames.All(n => n == string.Empty))
            {
                PrepareArray(conditionNames, newConditionName);
                PrepareArray(conditionValues, 0);
            }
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
                height += 10f;
            
            rect.size = new Vector2(conditionNameWidth + conditionValueWidth + 3 * labelFieldSpace, height);

            GUILayout.BeginArea(rect, nodeStyle);
            EditorGUILayout.LabelField("Set Node", labelStyle);

            for (var i = 0; i < amountOfParameters; i++)
            {
                DrawConditionLine(i);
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
        private void DrawConditionLine(int answerNumber)
        {
            EditorGUILayout.BeginHorizontal();
            
            conditionNames[answerNumber] = EditorGUILayout.TextField($"{conditionNames[answerNumber]}", 
                GUILayout.Width(conditionNameWidth));
            
            EditorGUILayout.Space(labelFieldSpace / 2);
            
            conditionValues[answerNumber] = EditorGUILayout.IntField(
                conditionValues[answerNumber], GUILayout.Width(conditionValueWidth));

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
