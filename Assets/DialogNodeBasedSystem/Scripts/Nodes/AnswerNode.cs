using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Answer Node", fileName = "New Answer Node")]
    public class AnswerNode : Node
    {
        [SerializeField] private int amountOfAnswers = 1;

        public List<AnswerData> answers = new List<AnswerData>();

        public SentenceNode parentSentenceNode;

        private const float lableFieldSpace = 18f;
        private const float textFieldWidth = 120f;

        private const float answerNodeWidth = 190f;

        public override LineConnectionColorsData ConnectionColors => new(Color.white);
        public override void CopyValues(Node target)
        {
            if (target is not AnswerNode answerNode)
                return;

            answerNode.answers = new List<AnswerData>(answers);
            answerNode.amountOfAnswers = amountOfAnswers;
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

            CalculateAmountOfAnswers();

            ChildNodes = new List<Node>(amountOfAnswers);
        }

        /// <summary>
        /// Draw Answer Node method
        /// </summary>
        /// <param name = "nodeStyle" ></ param >
        /// < param name="labelStyle"></param>
        public override void Draw(GUIStyle nodeStyle, GUIStyle labelStyle)
        {
            base.Draw(nodeStyle, labelStyle);

            ChildNodes.RemoveAll(item => item == null);

            rect.size = new Vector2(answerNodeWidth, 100 + CalculateAnswerNodeHeight());
            rect.width += EditorGUIUtility.singleLineHeight;

            GUILayout.BeginArea(rect, nodeStyle);
            EditorGUILayout.LabelField("Answer Node", labelStyle);

            for (int i = 0; i < amountOfAnswers; i++)
            {
                DrawAnswerLine(i + 1);
            }

            DrawAnswerNodeButtons();

            GUILayout.EndArea();
        }

        /// <summary>
        /// Determines the number of answers depending on answers list count
        /// </summary>
        public void CalculateAmountOfAnswers()
        {
            if (answers.Count == 0)
            {
                amountOfAnswers = 1;

                answers = new List<AnswerData>() { new AnswerData() };
            }
            else
            {
                amountOfAnswers = answers.Count;
            }
        }

        /// <summary>
        /// Draw answer line
        /// </summary>
        /// <param name="answerNumber"></param>
        /// <param name="iconPathOrName"></param>
        private void DrawAnswerLine(int answerNumber)
        {
            EditorGUILayout.BeginHorizontal();
            
            var answer = answers[answerNumber - 1];

            EditorGUILayout.LabelField($"{answerNumber}. ", 
                GUILayout.Width(lableFieldSpace));

            answer.answer = EditorGUILayout.TextField(answer.answer, 
                GUILayout.Width(textFieldWidth));

            if (GUILayout.Button("?", GUILayout.Width(EditorGUIUtility.singleLineHeight),
                    GUILayout.Height(EditorGUIUtility.singleLineHeight)))
            {
                answer.showOnCondition = !answer.showOnCondition;
            }

            EditorGUILayout.EndHorizontal();
            
            if (answer.showOnCondition)
            {
                EditorGUI.indentLevel += 2;
                EditorGUILayout.BeginHorizontal(GUILayout.Width(130));

                answer.conditionName = EditorGUILayout.TextField(answer.conditionName, GUILayout.Width(110));
                DrawEquationButton(answer);
                EditorGUI.indentLevel -= 2;
                answer.conditionValue = EditorGUILayout.IntField(answer.conditionValue, GUILayout.Width(20));
                
                EditorGUILayout.EndHorizontal();
            }
        }

        private void DrawEquationButton(AnswerData data)
        {
            var name = data.comparisonType switch
            {
                ComparisonType.Equal => "=",
                ComparisonType.NotEqual => "!=",
                ComparisonType.GreaterThan => ">",
                ComparisonType.LessThan => "<",
                ComparisonType.EqualGreaterThan => ">=",
                ComparisonType.EqualLessThan => "<=",
                _ => ""
            };
            
            if(GUILayout.Button(name, GUILayout.Width(30), GUILayout.Height(EditorGUIUtility.singleLineHeight), GUILayout.ExpandWidth(false)))
                data.comparisonType = (ComparisonType)(((int)data.comparisonType + 1) % Enum.GetValues(typeof(ComparisonType)).Length);
        }

        private void DrawAnswerNodeButtons()
        {
            if (GUILayout.Button("Add answer"))
            {
                IncreaseAmountOfAnswers();
            }

            if (GUILayout.Button("Remove answer"))
            {
                DecreaseAmountOfAnswers();
            }
        }

        /// <summary>
        /// Increase amount of answers and node height
        /// </summary>
        private void IncreaseAmountOfAnswers()
        {
            amountOfAnswers++;

            answers.Add(new AnswerData());
        }

        /// <summary>
        /// Decrease amount of answers and node height 
        /// </summary>
        private void DecreaseAmountOfAnswers()
        {
            if (answers.Count == 1)
            {
                return;
            }

            answers.RemoveAt(amountOfAnswers - 1);

            if (ChildNodes.Count == amountOfAnswers)
            {
                ChildNodes.RemoveAt(amountOfAnswers - 1);
            }

            amountOfAnswers--;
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
        /// Adding nodeToAdd Node to the ChildNodes array
        /// </summary>
        /// <param name="nodeToAdd"></param>
        /// <returns></returns>
        public override bool AddToChildConnectedNode(Node nodeToAdd)
        {
            Node sentenceNodeToAdd;

            if (nodeToAdd.GetType() != typeof(AnswerNode))
            {
                sentenceNodeToAdd = nodeToAdd;
            }
            else
            {
                return false;
            }

            if (IsCanAddToChildConnectedNode(sentenceNodeToAdd))
            {
                ChildNodes.Add(sentenceNodeToAdd);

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
        public float CalculateAnswerNodeHeight()
        {
            return answers.Aggregate(0f, (current, answerData) => current + 20 * (answerData.showOnCondition ? 2.2f : 1));
        }

        private bool IsCanAddToChildConnectedNode(Node nodeToAdd)
        {
            return nodeToAdd != this
                && ChildNodes.Count < amountOfAnswers 
                && !nodeToAdd.ChildNodes.Contains(this);
        }

#endif
    }
}