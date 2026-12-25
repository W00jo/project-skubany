using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace cherrydev
{
    public class DialogBehaviour : MonoBehaviour
    {
        private static readonly Key[] DigitKeys =
        {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5,
            Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        private static readonly Key[] NumpadKeys =
        {
            Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5,
            Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
        };

        [SerializeField] private float dialogCharDelay = 0.025f;
        [SerializeField] private List<Key> nextSentenceKeys = new() { Key.E, Key.Space };
        [SerializeField] private bool isCanSkippingText = true;
        [SerializeField] private bool allowNumberKeyAnswers = true;

        [Space(10)]
        [SerializeField] private UnityEvent onDialogStarted;
        [SerializeField] private UnityEvent onDialogFinished;
        [SerializeField] private UnityEvent onDialogCancelled;
        [SerializeField] private UnityEvent<string, int> onTriggerInvoked;

        private DialogNodeGraph currentNodeGraph;
        private Node currentNode;
        private AnswerNode activeAnswerNode;
        private readonly List<int> activeVisibleToRawAnswerIndices = new();
        private readonly List<string> activeVisibleAnswerTexts = new();

        private int maxAmountOfAnswerButtons;
        private int nodeEnteredFrame = -1;
        private int sentenceCompletedFrame = -1;

        private bool isDialogStarted;
        private bool isWaitingForAnswer;
        private bool isCurrentSentenceSkipped;
        private bool isSentenceFinishedWriting;

        private readonly Dictionary<string, string> tokenReplacements = new(StringComparer.OrdinalIgnoreCase);
        private Func<string, string> customTokenResolver;

        public static int ActiveDialogCount { get; private set; }
        public static bool InputBlocked { get; set; }

        public bool IsDialogStarted => isDialogStarted;
        public bool IsWaitingForAnswer => isWaitingForAnswer;

        public void RefreshActiveAnswers()
        {
            if (!isDialogStarted || !isWaitingForAnswer || activeAnswerNode == null)
            {
                return;
            }

            HandleAnswerNode(activeAnswerNode);
        }

        public bool IsCanSkippingText
        {
            get => isCanSkippingText;
            set => isCanSkippingText = value;
        }

        public bool AllowNumberKeyAnswers
        {
            get => allowNumberKeyAnswers;
            set => allowNumberKeyAnswers = value;
        }

        public event Action OnDialogStarted;
        public event Action OnDialogFinished;
        public event Action OnDialogCancelled;
        public event Action OnSentenceNodeActive;
        public event Action<string, string, Sprite> OnSentenceNodeActiveWithParameter;
        public event Action OnAnswerNodeActive;
        public event Action<int, int, AnswerNode> OnAnswerButtonSetUp;
        public event Action<int> OnMaxAmountOfAnswerButtonsCalculated;
        public event Action<int> OnAnswerNodeActiveWithParameter;
        public event Action<int, string> OnAnswerNodeSetUp;
        public event Action<IReadOnlyList<string>> OnAnswersDisplayed;
        public event Action OnDialogTextCharWrote;
        public event Action<string> OnDialogTextSkipped;
        public event Action OnSentenceCompleted;
        public event Action<DialogTriggerEvent> OnTriggerInvoked;

        public DialogExternalFunctionsHandler ExternalFunctionsHandler { get; private set; }

        private void Awake()
        {
            ExternalFunctionsHandler = new DialogExternalFunctionsHandler();

            if (nextSentenceKeys == null || nextSentenceKeys.Count == 0)
            {
                nextSentenceKeys = new List<Key> { Key.E, Key.Space };
            }
        }

        private void Update()
        {
            if (!isDialogStarted || InputBlocked)
            {
                return;
            }

            if (Time.frameCount <= nodeEnteredFrame)
            {
                return;
            }

            if (isWaitingForAnswer)
            {
                HandleNumberKeyAnswerSelection();
                return;
            }

            HandleSentenceInput();
        }

        public void RequestAdvanceOrSkip()
        {
            if (!isDialogStarted || isWaitingForAnswer)
            {
                return;
            }

            if (!isSentenceFinishedWriting && isCanSkippingText)
            {
                isCurrentSentenceSkipped = true;
            }
            else if (isSentenceFinishedWriting)
            {
                CheckForDialogNextNode();
            }
        }

        public void SetCharDelay(float value)
        {
            dialogCharDelay = Mathf.Max(0f, value);
        }

        public void SetNextSentenceKeys(List<Key> keys)
        {
            nextSentenceKeys = keys ?? new List<Key>();
        }

        private void OnDestroy()
        {
            if (isDialogStarted)
            {
                ActiveDialogCount = Mathf.Max(0, ActiveDialogCount - 1);
                isDialogStarted = false;
            }
        }

        public void SetToken(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            string normalizedKey = NormalizeTokenKey(key);
            tokenReplacements[normalizedKey] = value ?? string.Empty;
        }

        public void ClearTokens()
        {
            tokenReplacements.Clear();
        }

        public void SetTokenResolver(Func<string, string> resolver)
        {
            customTokenResolver = resolver;
        }

        public string ResolveTokens(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text ?? string.Empty;
            }

            string result = text;
            foreach (var kvp in tokenReplacements)
            {
                if (result.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    result = ReplaceIgnoreCase(result, kvp.Key, kvp.Value);
                }
            }

            if (customTokenResolver != null)
            {
                result = customTokenResolver(result) ?? result;
            }

            return result;
        }

        private static string NormalizeTokenKey(string key)
        {
            string trimmed = key.Trim();
            if (!trimmed.StartsWith("{"))
            {
                trimmed = "{" + trimmed;
            }

            if (!trimmed.EndsWith("}"))
            {
                trimmed += "}";
            }

            return trimmed;
        }

        private static string ReplaceIgnoreCase(string source, string oldValue, string newValue)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(oldValue))
            {
                return source;
            }

            int index = source.IndexOf(oldValue, StringComparison.OrdinalIgnoreCase);
            if (index < 0)
            {
                return source;
            }

            var sb = new System.Text.StringBuilder(source.Length);
            int previousIndex = 0;
            while (index >= 0)
            {
                sb.Append(source, previousIndex, index - previousIndex);
                sb.Append(newValue ?? string.Empty);
                previousIndex = index + oldValue.Length;
                index = source.IndexOf(oldValue, previousIndex, StringComparison.OrdinalIgnoreCase);
            }

            sb.Append(source, previousIndex, source.Length - previousIndex);
            return sb.ToString();
        }

        /// <summary>
        /// Start a dialog graph.
        /// </summary>
        public void StartDialog(DialogNodeGraph dialogNodeGraph)
        {
            if (dialogNodeGraph == null || dialogNodeGraph.nodesList == null || dialogNodeGraph.nodesList.Count == 0)
            {
                Debug.LogWarning("Dialog Graph is null or its node list is empty.");
                return;
            }

            StopAllCoroutines();

            if (!isDialogStarted)
            {
                ActiveDialogCount++;
            }

            isDialogStarted = true;
            isWaitingForAnswer = false;
            activeAnswerNode = null;
            activeVisibleToRawAnswerIndices.Clear();
            activeVisibleAnswerTexts.Clear();
            maxAmountOfAnswerButtons = 0;

            currentNodeGraph = dialogNodeGraph;
            nodeEnteredFrame = Time.frameCount;

            OnDialogStarted?.Invoke();
            onDialogStarted?.Invoke();

            DefineFirstNode(dialogNodeGraph);
            CalculateMaxAmountOfAnswerButtons();
            HandleDialogGraphCurrentNode(currentNode);
        }

        /// <summary>
        /// Immediately cancels an active dialog (e.g. when player walks away from NPC).
        /// </summary>
        public void CancelDialog()
        {
            if (!isDialogStarted)
            {
                return;
            }

            StopAllCoroutines();
            ResetRuntimeState();

            OnDialogCancelled?.Invoke();
            onDialogCancelled?.Invoke();

            OnDialogFinished?.Invoke();
            onDialogFinished?.Invoke();
        }

        public void BindExternalFunction(string funcName, Action function)
        {
            ExternalFunctionsHandler.BindExternalFunction(funcName, function);
        }

        public void AddListenerToDialogFinishedEvent(UnityAction action)
        {
            onDialogFinished.AddListener(action);
        }

        public void RemoveListenerFromDialogFinishedEvent(UnityAction action)
        {
            onDialogFinished.RemoveListener(action);
        }

        /// <summary>
        /// Selects one of the currently displayed answers by its visible 0-based index.
        /// </summary>
        public bool SelectAnswer(int visibleIndex)
        {
            if (!isDialogStarted || !isWaitingForAnswer || activeAnswerNode == null)
            {
                return false;
            }

            if (visibleIndex < 0 || visibleIndex >= activeVisibleToRawAnswerIndices.Count)
            {
                return false;
            }

            int rawIndex = activeVisibleToRawAnswerIndices[visibleIndex];
            Node nextNode = rawIndex < activeAnswerNode.ChildNodes.Count
                ? activeAnswerNode.ChildNodes[rawIndex]
                : null;

            isWaitingForAnswer = false;
            activeAnswerNode = null;
            activeVisibleToRawAnswerIndices.Clear();
            activeVisibleAnswerTexts.Clear();

            currentNode = nextNode;
            HandleNextNode();
            return true;
        }

        /// <summary>
        /// Setting currentNode field to Node and handling it.
        /// </summary>
        public void SetCurrentNodeAndHandleDialogGraph(Node node)
        {
            isWaitingForAnswer = false;
            activeAnswerNode = null;
            currentNode = node;
            HandleNextNode();
        }

        private void HandleDialogGraphCurrentNode(Node node)
        {
            StopAllCoroutines();
            nodeEnteredFrame = Time.frameCount;
            isWaitingForAnswer = false;
            isSentenceFinishedWriting = false;

            if (node == null)
            {
                FinishDialog();
                return;
            }

            switch (node)
            {
                case SentenceNode sentenceNode:
                    HandleSentenceNode(sentenceNode);
                    break;
                case AnswerNode answerNode:
                    HandleAnswerNode(answerNode);
                    break;
                case ChoiceNode choiceNode:
                    HandleChoiceNode(choiceNode);
                    break;
                case RandomNode randomNode:
                    HandleRandomNode(randomNode);
                    break;
                case SetNode setNode:
                    HandleSetNode(setNode);
                    break;
                case TriggerNode triggerNode:
                    HandleTriggerNode(triggerNode);
                    break;
                default:
                    FinishDialog();
                    break;
            }
        }

        private void HandleSentenceNode(SentenceNode sentenceNode)
        {
            isCurrentSentenceSkipped = false;
            isSentenceFinishedWriting = false;

            string resolvedSpeaker = ResolveTokens(sentenceNode.GetSentenceCharacterName());
            string resolvedText = ResolveTokens(sentenceNode.GetSentenceText() ?? string.Empty);

            OnSentenceNodeActive?.Invoke();
            OnSentenceNodeActiveWithParameter?.Invoke(
                resolvedSpeaker,
                resolvedText,
                sentenceNode.GetCharacterSprite());

            if (sentenceNode.IsExternalFunc())
            {
                ExternalFunctionsHandler.CallExternalFunction(sentenceNode.GetExternalFunctionName());
            }

            WriteDialogText(resolvedText);
        }

        private void HandleAnswerNode(AnswerNode answerNode)
        {
            int amountOfActiveButtons = 0;
            activeAnswerNode = answerNode;
            activeVisibleToRawAnswerIndices.Clear();
            activeVisibleAnswerTexts.Clear();

            OnAnswerNodeActive?.Invoke();

            int count = answerNode.answers.Count;
            for (int i = 0; i < count; i++)
            {
                var answer = answerNode.answers[i];

                if (answer.showOnCondition &&
                    !IsConditionMet(answer.conditionName, answer.conditionValue, answer.comparisonType))
                {
                    continue;
                }

                string resolvedAnswer = ResolveTokens(answer.answer);

                activeVisibleToRawAnswerIndices.Add(i);
                activeVisibleAnswerTexts.Add(resolvedAnswer);

                OnAnswerNodeSetUp?.Invoke(amountOfActiveButtons, resolvedAnswer);
                OnAnswerButtonSetUp?.Invoke(amountOfActiveButtons, i, answerNode);

                amountOfActiveButtons++;
            }

            if (amountOfActiveButtons == 0)
            {
                FinishDialog();
                return;
            }

            isWaitingForAnswer = true;
            OnAnswerNodeActiveWithParameter?.Invoke(amountOfActiveButtons);
            OnAnswersDisplayed?.Invoke(activeVisibleAnswerTexts);

            bool IsConditionMet(string conditionName, int conditionValue, ComparisonType comparison)
            {
                int value = ChoiceManager.GetChoiceValue(conditionName);

                return comparison switch
                {
                    ComparisonType.Equal => value == conditionValue,
                    ComparisonType.NotEqual => value != conditionValue,
                    ComparisonType.GreaterThan => value > conditionValue,
                    ComparisonType.LessThan => value < conditionValue,
                    ComparisonType.EqualGreaterThan => value >= conditionValue,
                    ComparisonType.EqualLessThan => value <= conditionValue,
                    _ => false
                };
            }
        }

        private void HandleChoiceNode(ChoiceNode choiceNode)
        {
            choiceNode.PrepareDictionary();

            bool conditionsMet = choiceNode.conditions.All(c => IsConditionMet(c.Key, c.Value));
            Node nextNode = conditionsMet ? choiceNode.positiveResultChildNode : choiceNode.negativeResultChildNode;

            currentNode = nextNode;
            HandleNextNode();

            bool IsConditionMet(string conditionName, List<int> requiredValues)
            {
                return requiredValues.Contains(ChoiceManager.GetChoiceValue(conditionName));
            }
        }

        private void HandleRandomNode(RandomNode randomNode)
        {
            var possibleOutcomes = new List<int>();

            int count = Mathf.Min(randomNode.weights.Count, randomNode.ChildNodes.Count);
            for (int i = 0; i < count; i++)
            {
                int weight = Mathf.Max(1, randomNode.weights[i]);
                for (int j = 0; j < weight; j++)
                {
                    possibleOutcomes.Add(i);
                }
            }

            if (possibleOutcomes.Count == 0)
            {
                FinishDialog();
                return;
            }

            currentNode = randomNode.ChildNodes[possibleOutcomes[Random.Range(0, possibleOutcomes.Count)]];
            HandleNextNode();
        }

        private void HandleTriggerNode(TriggerNode triggerNode)
        {
            for (int i = 0; i < triggerNode.AmountOfParameters && i < triggerNode.triggerDates.Length; i++)
            {
                var data = triggerNode.triggerDates[i];
                var triggerEvent = new DialogTriggerEvent(triggerNode.toMainMission, triggerNode.sideMissionName, data);

                Debug.Log($"[DialogTrigger] '{data.triggerName}' ({data.triggerType} {data.triggerValue})");
                OnTriggerInvoked?.Invoke(triggerEvent);
                onTriggerInvoked?.Invoke(data.triggerName, data.triggerValue);
            }

            currentNode = triggerNode.ChildNodes.Count == 0 ? null : triggerNode.ChildNodes[0];
            HandleNextNode();
        }

        private void HandleSetNode(SetNode setNode)
        {
            for (int i = 0; i < setNode.AmountOfParameters && i < setNode.conditionNames.Length; i++)
            {
                ChoiceManager.SetChoiceValue(setNode.conditionNames[i], setNode.conditionValues[i]);
            }

            currentNode = setNode.ChildNodes.Count == 0 ? null : setNode.ChildNodes[0];
            HandleNextNode();
        }

        private void DefineFirstNode(DialogNodeGraph dialogNodeGraph)
        {
            var sortedNodes = dialogNodeGraph.nodesList
                .Where(n => n != null)
                .OrderBy(n => n.rect.x)
                .ToList();

            if (sortedNodes.Count == 0)
            {
                currentNode = null;
                return;
            }

            foreach (Node node in sortedNodes)
            {
                if (node is SentenceNode or ChoiceNode or RandomNode)
                {
                    bool hasChildren = node.ChildNodes != null && node.ChildNodes.Any(c => c != null);
                    if (node is ChoiceNode cn && (cn.positiveResultChildNode != null || cn.negativeResultChildNode != null))
                    {
                        hasChildren = true;
                    }

                    if (hasChildren)
                    {
                        currentNode = node;
                        return;
                    }
                }
            }

            currentNode = sortedNodes[0];
        }

        private void HandleNextNode()
        {
            if (currentNode != null)
            {
                HandleDialogGraphCurrentNode(currentNode);
            }
            else
            {
                FinishDialog();
            }
        }

        private void FinishDialog()
        {
            ResetRuntimeState();
            OnDialogFinished?.Invoke();
            onDialogFinished?.Invoke();
        }

        private void ResetRuntimeState()
        {
            if (isDialogStarted)
            {
                ActiveDialogCount = Mathf.Max(0, ActiveDialogCount - 1);
            }

            isDialogStarted = false;
            isWaitingForAnswer = false;
            isCurrentSentenceSkipped = false;
            isSentenceFinishedWriting = false;
            sentenceCompletedFrame = -1;
            activeAnswerNode = null;
            activeVisibleToRawAnswerIndices.Clear();
            activeVisibleAnswerTexts.Clear();
            currentNode = null;
            currentNodeGraph = null;
        }

        private void WriteDialogText(string text)
        {
            StartCoroutine(WriteDialogTextRoutine(text));
        }

        private IEnumerator WriteDialogTextRoutine(string text)
        {
            if (dialogCharDelay <= 0f)
            {
                OnDialogTextSkipped?.Invoke(text);
            }
            else
            {
                foreach (char _ in text)
                {
                    if (isCurrentSentenceSkipped)
                    {
                        OnDialogTextSkipped?.Invoke(text);
                        break;
                    }

                    OnDialogTextCharWrote?.Invoke();
                    yield return new WaitForSeconds(dialogCharDelay);
                }
            }

            isSentenceFinishedWriting = true;
            sentenceCompletedFrame = Time.frameCount;
            OnSentenceCompleted?.Invoke();
        }

        private void CheckForDialogNextNode()
        {
            if (currentNode != null && currentNode.ChildNodes.Count >= 1 && currentNode.ChildNodes[0] != null)
            {
                currentNode = currentNode.ChildNodes[0];
                HandleDialogGraphCurrentNode(currentNode);
            }
            else
            {
                FinishDialog();
            }
        }

        private void CalculateMaxAmountOfAnswerButtons()
        {
            foreach (Node node in currentNodeGraph.nodesList)
            {
                if (node is AnswerNode answerNode && answerNode.answers.Count > maxAmountOfAnswerButtons)
                {
                    maxAmountOfAnswerButtons = answerNode.answers.Count;
                }
            }

            OnMaxAmountOfAnswerButtonsCalculated?.Invoke(maxAmountOfAnswerButtons);
        }

        private void HandleSentenceInput()
        {
            if (!CheckNextSentenceKeyPressed())
            {
                return;
            }

            if (!isSentenceFinishedWriting)
            {
                if (isCanSkippingText && !isCurrentSentenceSkipped)
                {
                    isCurrentSentenceSkipped = true;
                }
            }
            else if (Time.frameCount > sentenceCompletedFrame)
            {
                CheckForDialogNextNode();
            }
        }

        private void HandleNumberKeyAnswerSelection()
        {
            if (!allowNumberKeyAnswers)
            {
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            int maxChoices = Mathf.Min(activeVisibleToRawAnswerIndices.Count, DigitKeys.Length);
            for (int i = 0; i < maxChoices; i++)
            {
                if (keyboard[DigitKeys[i]].wasPressedThisFrame || keyboard[NumpadKeys[i]].wasPressedThisFrame)
                {
                    SelectAnswer(i);
                    return;
                }
            }
        }

        private bool CheckNextSentenceKeyPressed()
        {
            if (Time.frameCount <= nodeEnteredFrame)
            {
                return false;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return false;
            }

            for (int i = 0; i < nextSentenceKeys.Count; i++)
            {
                var key = nextSentenceKeys[i];
                if (key != Key.None && keyboard[key].wasPressedThisFrame)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
