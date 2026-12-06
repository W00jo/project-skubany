using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace cherrydev
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Nodes/Sentence Node", fileName = "New Sentence Node")]
    public class SentenceNode : Node
    {
        [SerializeField] private Sentence sentence;

        [Space(7)]
        [SerializeField] private bool isExternalFunc;
        [SerializeField] private string externalFunctionName;

        private string externalButtonLable;

        private const float lableFieldSpace = 47f;
        private const float textFieldWidth = 200;

        private GUIStyle textStyle;

        public override LineConnectionColorsData ConnectionColors => new (Color.white);
        public override void CopyValues(Node target)
        {
            if (target is not SentenceNode sentenceNode)
                return;

            sentenceNode.sentence = sentence;
            sentenceNode.isExternalFunc = isExternalFunc;
            sentenceNode.externalFunctionName = externalFunctionName;
        }

        /// <summary>
        /// Returning external function name
        /// </summary>
        /// <returns></returns>
        public string GetExternalFunctionName()
        {
            return externalFunctionName;
        }

        /// <summary>
        /// Returning sentence character name
        /// </summary>
        /// <returns></returns>
        public string GetSentenceCharacterName()
        {
            return sentence.characterName;
        }

        /// <summary>
        /// Setting sentence character name
        /// </summary>
        public void SetCharacterName(string characterName)
        {
            sentence.characterName = characterName;
        }

        /// <summary>
        /// Setting sentence character sprite
        /// </summary>
        public void SetCharacterSprite(Sprite sprite)
        {
            sentence.characterSprite = sprite;
        }

        /// <summary>
        /// Setting sentence text
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public void SetSentenceText(string text)
        {
            sentence.text = text;
        }

        /// <summary>
        /// Returning sentence text
        /// </summary>
        /// <returns></returns>
        public string GetSentenceText()
        {
            return sentence.text;
        }

        /// <summary>
        /// Returning sentence character sprite
        /// </summary>
        /// <returns></returns>
        public Sprite GetCharacterSprite()
        {
            return sentence.characterSprite;
        }

        /// <summary>
        /// Returns the value of a isExternalFunc boolean field
        /// </summary>
        /// <returns></returns>
        public bool IsExternalFunc()
        {
            return isExternalFunc;
        }

#if UNITY_EDITOR

        /// <summary>
        /// Draw Sentence Node method
        /// </summary>
        /// <param name="nodeStyle"></param>
        /// <param name="labelStyle"></param>
        public override void Draw(GUIStyle nodeStyle, GUIStyle labelStyle)
        {
            base.Draw(nodeStyle, labelStyle);
            
            textStyle = new GUIStyle(EditorStyles.textArea) {wordWrap = true};

            rect.width = textFieldWidth + 100;
            rect.height = 100;
            if(isExternalFunc) rect.height += EditorGUIUtility.singleLineHeight;
            rect.height += textStyle.CalcHeight(new GUIContent(GetSentenceText()), textFieldWidth) + 50;

            GUILayout.BeginArea(rect, nodeStyle);

            EditorGUILayout.LabelField("Sentence Node", labelStyle);

            EditorGUILayout.BeginHorizontal();
                DrawCharacterIcon();
                DrawCharacterNameFieldHorizontal();
                GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            DrawSentenceTextFieldHorizontal();
            DrawExternalFunctionTextField();

            if (GUILayout.Button(externalButtonLable))
            {
                isExternalFunc = !isExternalFunc;
            }

            GUILayout.EndArea();
        }

        private void DrawCharacterIcon()
        {
            var sprite = EditorGUILayout.ObjectField(
                new GUIContent(), 
                sentence.characterSprite, typeof(Sprite), false,
                GUILayout.Width(50));
            sentence.characterSprite = (Sprite)sprite;
        }

        /// <summary>
        /// Draw label and text fields for char name
        /// </summary>
        private void DrawCharacterNameFieldHorizontal()
        {
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField($"Name ");
            sentence.characterName = EditorGUILayout.TextField(sentence.characterName);
            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Draw label and text fields for sentence text
        /// </summary>
        private void DrawSentenceTextFieldHorizontal()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Text ", GUILayout.Width(lableFieldSpace));
            sentence.text = EditorGUILayout.TextArea(sentence.text, textStyle , GUILayout.Width(textFieldWidth));
            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Draw label and text fields for external function, 
        /// depends on IsExternalFunc boolean field
        /// </summary>
        private void DrawExternalFunctionTextField()
        {
            if (isExternalFunc)
            {
                externalButtonLable = "Remove external func";

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Func Name ", GUILayout.Width(lableFieldSpace));
                externalFunctionName = EditorGUILayout.TextField(externalFunctionName,
                    GUILayout.Width(textFieldWidth));
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                externalButtonLable = "Add external func";
            }
        }

        /// <summary>
        /// Adding nodeToAdd Node to the childNode field
        /// </summary>
        /// <param name="nodeToAdd"></param>
        /// <returns></returns>
        public override bool AddToChildConnectedNode(Node nodeToAdd)
        {
            if (nodeToAdd == this)
            {
                return false;
            }
            
            if (nodeToAdd != null && nodeToAdd.ChildNodes.Contains(this))
            {
                return false;
            }

            ChildNodes = new List<Node> { nodeToAdd };
            return true;
        }

        /// <summary>
        /// Adding nodeToAdd Node to the parentNode field
        /// </summary>
        /// <param name="nodeToAdd"></param>
        /// <returns></returns>
        public override bool AddToParentConnectedNode(Node nodeToAdd)
        {
            SentenceNode sentenceNodeToAdd;

            if (nodeToAdd is AnswerNode)
            {
                return false;
            }

            if (nodeToAdd is SentenceNode sentenceNode)
            {
                nodeToAdd = sentenceNode;

                if (nodeToAdd == this)
                {
                    return false;
                }
                
                sentenceNodeToAdd = sentenceNode;

                if (sentenceNodeToAdd.ChildNodes.Contains(this))
                {
                    return true;
                }
            }

            return true;
        }

#endif
    }
}