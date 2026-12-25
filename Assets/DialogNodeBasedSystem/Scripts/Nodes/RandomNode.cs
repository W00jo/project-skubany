using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Random Node", fileName = "New Random Node")]
    public class RandomNode : Node
    {
        [SerializeField] private int amountOfWeights = 1;
        private const int maxAmountOfWeights = 10;

        public SentenceNode parentSentenceNode;

        public List<int> weights = new ();

        private const float labelFieldSpace = 18f;
        
        private const float chanceWidth = 120f;
        private const float randomNodeHeight = 115f;

        private const float rowSpace = 3f;
        

        private float currentConditionNodeHeight = 115f + rowSpace;
        private float additionalConditionNodeHeight = 26f + rowSpace;
        
        public override LineConnectionColorsData ConnectionColors => new(Color.white);
        public override void CopyValues(Node target)
        {
            if (target is not RandomNode randomNode)
                return;
            
            randomNode.amountOfWeights = amountOfWeights;
            randomNode.weights = new List<int>(weights);
        }

        private void PrepareArray(string[] array, string defaultValue)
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
            
            CalculateAmountOfWeights();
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
            if(amountOfWeights > 1)
                height += 10f;
            
            rect.size = new Vector2(chanceWidth + 3 * labelFieldSpace, height);

            GUILayout.BeginArea(rect, nodeStyle);
            EditorGUILayout.LabelField("Random Node", labelStyle);

            for (var i = 0; i < amountOfWeights; i++)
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
        /// Draw answer line
        /// </summary>
        /// <param name="answerNumber"></param>
        private void DrawConditionLine(int answerNumber)
        {
            EditorGUILayout.BeginHorizontal();
            
            EditorGUILayout.Space(labelFieldSpace / 2);
            
            var text = EditorGUILayout.TextField(
                weights[answerNumber].ToString(), GUILayout.Width(chanceWidth));
            text = Regex.Replace(text, @"[^0-9]", "");

            weights[answerNumber] = Mathf.Max(1, int.Parse(text));
            
            EditorGUILayout.EndHorizontal();
        }

        private void DrawConditionNodeButtons()
        {
            if (amountOfWeights < maxAmountOfWeights && GUILayout.Button("Add option"))
            {
                IncreaseAmountOfConditions();
            }

            if (amountOfWeights > 1 && GUILayout.Button("Remove option"))
            {
                DecreaseAmountOfConditions();
            }
        }
        
        public void CalculateAmountOfWeights()
        {
            if (weights.Count == 0)
            {
                amountOfWeights = 1;

                weights = new List<int>() { 1 };
            }
            else
            {
                amountOfWeights = weights.Count;
            }
        }

        /// <summary>
        /// Increase amount of answers and node height
        /// </summary>
        private void IncreaseAmountOfConditions()
        {
            amountOfWeights++;
            
            weights.Add(1);

            currentConditionNodeHeight += additionalConditionNodeHeight;
        }
        
        /// <summary>
        /// Decrease amount of answers and node height 
        /// </summary>
        private void DecreaseAmountOfConditions()
        {
            if (amountOfWeights == 1)
            {
                return;
            }
            
            amountOfWeights--;

            weights.Remove(amountOfWeights);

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
                ChildNodes.Add(nodeToAdd);
                
                RecalculateChildNodesOrder();

                return true;
            }

            return false;
        }

        private void RecalculateChildNodesOrder()
        {
            ChildNodes.Sort((n1, n2) => (int)(n1.rect.y - n2.rect.y));
        }

        /// <summary>
        /// Calculate answer node height based on amount of answers
        /// </summary>
        public void CalculateAnswerNodeHeight()
        {
            currentConditionNodeHeight = randomNodeHeight;

            for (int i = 0; i < amountOfWeights - 1; i++)
            {
                currentConditionNodeHeight += additionalConditionNodeHeight;
            }
        }

        private bool IsCanAddToChildConnectedNode(Node nodeToAdd)
        {
            return nodeToAdd != this
                && ChildNodes.Count < amountOfWeights
                && !nodeToAdd.ChildNodes.Contains(this);
        }

#endif
    }
}
