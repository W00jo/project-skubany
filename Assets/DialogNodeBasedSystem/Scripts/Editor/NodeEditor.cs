using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace cherrydev
{
    public class NodeEditor : EditorWindow
    {
        private static DialogNodeGraph currentNodeGraph;
        private Node currentNode;
        private Node[] copiedNodes;
        private KeyCode lastPressedKey;
        private bool pressedKeyThisFrame;

        private float zoomScale = 1f;
        private const float minZoomScale = 0.5f;
        private const float maxZoomScale = 2f;
        private Vector2 zoomPivot;
        
        private GUIStyle nodeStyle;
        private GUIStyle selectedNodeStyle;

        private GUIStyle lableStyle;

        private Rect selectionRect;
        private Vector2 mouseScrollClickPosition;

        private Vector2 graphOffset;
        private Vector2 graphDrag;

        private const float nodeWidth = 190f;
        private const float nodeHeight = 135f;

        private const float connectingLineWidth = 2f;
        private const float connectingLineArrowSize = 4f;

        private const int lableFontSize = 12;

        private const int nodePadding = 20;
        private const int nodeBorder = 10;

        private const float gridLargeLineSpacing = 100f;
        private const float gridSmallLineSpacing = 25;

        private bool isScrollWheelDragging = false;

        /// <summary>
        /// Define nodes and lable style parameters on enable
        /// </summary>
        private void OnEnable()
        {
            Selection.selectionChanged += ChangeEditorWindowOnSelection;
            Undo.undoRedoPerformed += OnUndoRedo;

            nodeStyle = new GUIStyle();
            nodeStyle.normal.background = EditorGUIUtility.Load(StringConstants.Node) as Texture2D;
            nodeStyle.padding = new RectOffset(nodePadding, nodePadding, nodePadding, nodePadding);
            nodeStyle.border = new RectOffset(nodeBorder, nodeBorder, nodeBorder, nodeBorder);

            selectedNodeStyle = new GUIStyle();
            selectedNodeStyle.normal.background = EditorGUIUtility.Load(StringConstants.SelectedNode) as Texture2D;
            selectedNodeStyle.padding = new RectOffset(nodePadding, nodePadding, nodePadding, nodePadding);
            selectedNodeStyle.border = new RectOffset(nodeBorder, nodeBorder, nodeBorder, nodeBorder);

            lableStyle = new GUIStyle();
            lableStyle.alignment = TextAnchor.MiddleLeft;
            lableStyle.fontSize = lableFontSize;
            lableStyle.normal.textColor = Color.white;
        }

        /// <summary>
        /// Saving all changes and unsubscribing from events
        /// </summary>
        private void OnDisable()
        {
            Selection.selectionChanged -= ChangeEditorWindowOnSelection;
            Undo.undoRedoPerformed -= OnUndoRedo;
            
            currentNodeGraph.nodesList.ForEach(n => n.SaveNode());

            AssetDatabase.SaveAssets();
            SaveChanges();
        }

        /// <summary>
        /// Open Node Editor Window when Node Graph asset is double clicked in the inspector
        /// </summary>
        /// <param name="instanceID"></param>
        /// <param name="line"></param>
        /// <returns></returns>
        [OnOpenAsset(0)]
        public static bool OnDoubleClickAsset(int instanceID, int line)
        {
#if UNITY_6000_3_OR_NEWER
            DialogNodeGraph nodeGraph = EditorUtility.EntityIdToObject(instanceID) as DialogNodeGraph;
#else
            DialogNodeGraph nodeGraph = EditorUtility.InstanceIDToObject(instanceID) as DialogNodeGraph;
#endif

            if (currentNodeGraph != null)
            {
                SetUpNodes();
            }

            if (nodeGraph != null)
            {
                OpenWindow();

                currentNodeGraph = nodeGraph;

                SetUpNodes();

                return true;
            }

            return false;
        }

        public static void SetCurrentNodeGraph(DialogNodeGraph nodeGraph)
        {
            currentNodeGraph = nodeGraph;
        }

        /// <summary>
        /// Open Node Editor window
        /// </summary>
        [MenuItem("Dialog Node Based Editor", menuItem = "Window/Dialog Node Based Editor")]
        public static void OpenWindow()
        {
            NodeEditor window = (NodeEditor)GetWindow(typeof(NodeEditor));
            window.titleContent = new GUIContent("Dialog Graph Editor");
            window.Show();

        }

        /// <summary>
        /// Rendering and handling GUI events
        /// </summary>
        private void OnGUI()
        {
            if (currentNodeGraph != null)
            {
                ReorderNodes();
                DrawDraggedLine();
                DrawNodeConnection();
                DrawGridBackground(gridSmallLineSpacing, 0.2f, Color.gray);
                DrawGridBackground(gridLargeLineSpacing, 0.2f, Color.gray);
                ProcessEvents(Event.current);
                DrawNodes();
            }

            if (GUI.changed)
                Repaint();
            
            HandleInput();
        }
        
        private void OnUndoRedo()
        {
            if (currentNodeGraph == null) 
                return;
            
            RefreshNodesList();
            
            foreach (var node in currentNodeGraph.nodesList)
            {
                node.Initialise(node.rect, node.name, currentNodeGraph);
            }

            Repaint();
        }

        private void HandleInput()
        {
            var eventKey = Event.current;
            
            if (eventKey.keyCode == KeyCode.None)
            {
                pressedKeyThisFrame = false;
                return;
            }
            
            if (pressedKeyThisFrame)
                return;
            
            if(KeyPressed(KeyCode.Delete) || CtrlAnd(KeyCode.D))
                MakeOperation(() => RemoveSelectedNodes(mouseScrollClickPosition));
            
            if(CtrlAnd(KeyCode.C))
                MakeOperation(CopyNode);
            if(CtrlAnd(KeyCode.V))
                MakeOperation(PasteNode);
            if(CtrlAnd(KeyCode.Z))
                MakeOperation(Undo.PerformUndo);
            if(CtrlAnd(KeyCode.Y))
                MakeOperation(Undo.PerformRedo);
            if(CtrlAnd(KeyCode.A))
                MakeOperation(() => SelectAllNodes(Event.current.mousePosition));
            if(CtrlAnd(KeyCode.R))
                MakeOperation(RemoveConnectionsFromSelectedNodes);
            
            lastPressedKey = eventKey.keyCode;

            return;
            
            bool KeyPressed(KeyCode keyCode) => eventKey.keyCode == keyCode && lastPressedKey != keyCode;
            bool CtrlAnd(KeyCode keyCode) => eventKey.control && KeyPressed(keyCode);
            void MakeOperation(Action action)
            {
                pressedKeyThisFrame = true;
                action.Invoke();
            }
        }

        private void CopyNode()
        {
            Selection.activeObject = null;
            copiedNodes = currentNodeGraph.nodesList.FindAll(n => n.isSelected).ToArray();
        }

        private void PasteNode()
        {
            if(copiedNodes == null)
                return;
            
            Selection.activeObject = null;
            
            currentNodeGraph.nodesList.ForEach(n => n.isSelected = false);
            
            foreach (var node in copiedNodes)
            {
                Node newNode = null;
                switch (node)
                {
                    case SentenceNode:
                        newNode = CreateInstance<SentenceNode>();
                        break;
                    case AnswerNode:
                        newNode = CreateInstance<AnswerNode>();
                        break;
                    case ChoiceNode:
                        newNode = CreateInstance<ChoiceNode>();
                        break;
                    case SetNode:
                        newNode = CreateInstance<SetNode>();
                        break;
                    case RandomNode:
                        newNode = CreateInstance<RandomNode>();
                        break;
                    case TriggerNode:
                        newNode = CreateInstance<TriggerNode>();
                        break;
                }
            
                node.CopyValues(newNode);

                currentNodeGraph.nodesList.Add(newNode);

                newNode!.Initialise(new Rect(node.rect.position + new Vector2(15, 15), new Vector2(nodeWidth, nodeHeight)), node.GetType().Name, currentNodeGraph);
                newNode!.isSelected = true;

                AssetDatabase.AddObjectToAsset(newNode, currentNodeGraph);
            }
            
            AssetDatabase.SaveAssets();
        }

        private void RemoveConnectionsFromSelectedNodes()
        {
            currentNodeGraph.nodesList
                .FindAll(n => n.isSelected)
                .ForEach(n => n.RemoveChildConnections());
        }
        
        private void ReorderNodes()
        {
            if (currentNodeGraph.nodesList == null)
                return;
            
            currentNodeGraph.nodesList.Sort((x, y) => (int)(x.rect.y - y.rect.y));
        }
        
        /// <summary>
        /// Setting up nodes when opening the editor
        /// </summary>
        private static void SetUpNodes()
        {
            foreach (Node node in currentNodeGraph.nodesList)
            {
                if (node.GetType() == typeof(AnswerNode))
                {
                    AnswerNode answerNode = (AnswerNode)node;
                    answerNode.CalculateAmountOfAnswers();
                }
            }
        }

        /// <summary>
        /// Draw connection line when we drag it
        /// </summary>
        private void DrawDraggedLine()
        {
            if (currentNodeGraph.linePosition != Vector2.zero)
            {
                Handles.DrawBezier(currentNodeGraph.nodeToDrawLineFrom.rect.center, currentNodeGraph.linePosition,
                   currentNodeGraph.nodeToDrawLineFrom.rect.center, currentNodeGraph.linePosition,
                   Color.white, null, connectingLineWidth);
            }
        }

        /// <summary>
        /// Draw connections in the editor window between nodes
        /// </summary>
        private void DrawNodeConnection()
        {
            if (currentNodeGraph.nodesList == null)
            {
                return;
            }

            foreach (Node node in currentNodeGraph.nodesList)
            {
                Node childNode = null;

                var nodes = node.ChildNodes.Where(t => t != null).ToArray();
                
                for(var i = 0; i < nodes.Length; i++)
                {
                    childNode = nodes[i];

                    DrawConnectionLine(node, childNode, i);
                }
            }
        }

        /// <summary>
        /// Draw connection line from parent to child node
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="childNode"></param>
        private void DrawConnectionLine(Node parentNode, Node childNode, int connectionIndex)
        {
            Vector2 startPosition = parentNode.rect.center;
            Vector2 endPosition = childNode.rect.center;

            Vector2 midPosition = (startPosition + endPosition) / 2;
            Vector2 direction = endPosition - startPosition;

            Vector2 arrowTailPoint1 = midPosition - new Vector2(-direction.y, direction.x).normalized * connectingLineArrowSize;
            Vector2 arrowTailPoint2 = midPosition + new Vector2(-direction.y, direction.x).normalized * connectingLineArrowSize;

            Vector2 arrowHeadPoint = midPosition + direction.normalized * connectingLineArrowSize;

            Color lineColor = parentNode.ConnectionColors.GetLineColor(connectionIndex);

            Handles.DrawBezier(arrowHeadPoint, arrowTailPoint1, arrowHeadPoint, arrowTailPoint1,
                lineColor, null, connectingLineWidth);
            Handles.DrawBezier(arrowHeadPoint, arrowTailPoint2, arrowHeadPoint, arrowTailPoint2,
                lineColor, null, connectingLineWidth);

            Handles.DrawBezier(startPosition, endPosition, startPosition, endPosition,
                lineColor, null, connectingLineWidth);

            GUI.changed = true;
        }

        /// <summary>
        /// Draw grid background lines for node editor window
        /// </summary>
        /// <param name="gridSize"></param>
        /// <param name="gridOpacity"></param>
        /// <param name="color"></param>
        private void DrawGridBackground(float gridSize, float gridOpacity, Color color)
        {
            //gridSize *= zoomScale;
            
            int verticalLineCount = Mathf.CeilToInt((position.width + gridSize) / gridSize * maxZoomScale);
            int horizontalLineCount = Mathf.CeilToInt((position.height + gridSize) / gridSize * maxZoomScale);

            Handles.color = new Color(color.r, color.g, color.b, gridOpacity);

            graphOffset += graphDrag * 0.5f;

            Vector3 gridOffset = new Vector3(graphOffset.x % gridSize, graphOffset.y % gridSize, 0);

            for (int i = 0; i < verticalLineCount; i++)
            {
                var startPoint = new Vector3(gridSize * i, -gridSize, 0) + gridOffset;
                var endPoint = new Vector3(gridSize * i, (position.height + gridSize) / zoomScale, 0f) + gridOffset;
                
                Handles.DrawLine(startPoint, endPoint);
            }

            for (int j = 0; j < horizontalLineCount; j++)
            {
                var startPos = new Vector3(-gridSize, gridSize * j, 0) + gridOffset;
                var endPos = new Vector3((position.width + gridSize) / zoomScale, gridSize * j, 0f) + gridOffset;
                
                Handles.DrawLine(startPos, endPos);
            }

            Handles.color = Color.white;
        }

        /// <summary>
        /// Call Draw method from all existing nodes in nodes list
        /// </summary>
        private void DrawNodes()
        {
            if (currentNodeGraph.nodesList == null)
            {
                return;
            }

            foreach (var node in currentNodeGraph.nodesList)
            {
                node.Draw(node.isSelected ? selectedNodeStyle : nodeStyle, lableStyle);
            }

            GUI.changed = true;
        }

        /// <summary>
        /// Process events
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessEvents(Event currentEvent)
        {
            graphDrag = Vector2.zero;

            if (currentNode == null || currentNode.isDragging == false && Event.current.type == EventType.MouseDown)
            {
                GUI.FocusControl(null);
                
                currentNode = GetHighlightedNode(currentEvent.mousePosition);

                if (currentEvent.type == EventType.MouseDown)
                {
                    if (currentNode)
                    {
                        if(!Event.current.shift)
                            UnselectAllNodes();
                        
                        currentNode.isSelected = true;
                    }
                    else
                    {
                        UnselectAllNodes();
                    }
                }
            }
            
            if (currentNode == null || currentNodeGraph.nodeToDrawLineFrom != null)
            {
                ProcessNodeEditorEvents(currentEvent);
            }
            else
                currentNodeGraph.nodesList
                    .FindAll(n => n.isSelected)
                    .ForEach(n => n.ProcessNodeEvents(currentEvent));
        }

        private void UnselectAllNodes()
        {
            currentNodeGraph.nodesList.ForEach(n => n.isSelected = false);
        }

        /// <summary>
        /// Process all events
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessNodeEditorEvents(Event currentEvent)
        {
            switch (currentEvent.type)
            {
                case EventType.MouseDown:
                    ProcessMouseDownEvent(currentEvent);
                    break;

                case EventType.MouseUp:
                    ProcessMouseUpEvent(currentEvent);
                    break;

                case EventType.MouseDrag:
                    ProcessMouseDragEvent(currentEvent);
                    break;

                case EventType.Repaint:
                    SelectNodesBySelectionRect(currentEvent.mousePosition);
                    break;
            }
        }

        /// <summary>
        /// Process mouse down event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessMouseDownEvent(Event currentEvent)
        {
            if (currentEvent.button == 1)
            {
                ProcessRightMouseDownEvent(currentEvent);
            }
            else if (currentEvent.button == 0 && currentNodeGraph.nodesList != null)
            {
                ProcessLeftMouseDownEvent(currentEvent);
            }
        }

        /// <summary>
        /// Process right mouse click event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessRightMouseDownEvent(Event currentEvent)
        {
            if (GetHighlightedNode(currentEvent.mousePosition) == null)
            {
                ShowContextMenu(currentEvent.mousePosition);
            }
        }

        /// <summary>
        /// Process left mouse click event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessLeftMouseDownEvent(Event currentEvent)
        {
        }
        
        /// <summary>
        /// Process mouse up event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessMouseUpEvent(Event currentEvent)
        {
            if (currentEvent.button == 1)
            {
                ProcessRightMouseUpEvent(currentEvent);
            }
            else if (currentEvent.button == 2)
            {
                ProcessScrollWheelUpEvent(currentEvent);
            }
        }

        /// <summary>
        /// Process right mouse up event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessRightMouseUpEvent(Event currentEvent)
        {
            if (currentNodeGraph.nodeToDrawLineFrom != null)
            {
                CheckLineConnection(currentEvent);
                ClearDraggedLine();
            }
        }

        /// <summary>
        /// Process scroll wheel up event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessScrollWheelUpEvent(Event currentEvent)
        {
            selectionRect = new Rect(0, 0, 0, 0);
            isScrollWheelDragging = false;
        }

        /// <summary>
        /// Process mouse drag event
        /// </summary>
        /// <param name="currentEvent"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void ProcessMouseDragEvent(Event currentEvent)
        {
            if (currentEvent.button == 0)
            {
                ProcessLeftMouseDragEvent(currentEvent);
            }
            else if (currentEvent.button == 1)
            {
                ProcessRightMouseDragEvent(currentEvent);
            }
        }

        /// <summary>
        /// Process left mouse drag event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessLeftMouseDragEvent(Event currentEvent)
        {
            graphDrag = currentEvent.delta / zoomScale;

            currentNodeGraph.nodesList.ForEach(n => n.DragNode(graphDrag));

            GUI.changed = true;
        }

        /// <summary>
        /// Process right mouse drag event
        /// </summary>
        /// <param name="currentEvent"></param>
        private void ProcessRightMouseDragEvent(Event currentEvent)
        {
            if (currentNodeGraph.nodeToDrawLineFrom != null)
            {
                DragConnectiongLine(currentEvent.delta);
                GUI.changed = true;
            }
        }

        /// <summary>
        /// Drag connecting line from the node
        /// </summary>
        /// <param name="delta"></param>
        private void DragConnectiongLine(Vector2 delta)
        {
            currentNodeGraph.linePosition += delta;
        }

        /// <summary>
        /// Check line connect when right mouse up
        /// </summary>
        /// <param name="currentEvent"></param>
        private void CheckLineConnection(Event currentEvent)
        {
            if (currentNodeGraph.nodeToDrawLineFrom != null)
            {
                Node node = GetHighlightedNode(currentEvent.mousePosition);

                if (node != null)
                {
                    currentNodeGraph.nodeToDrawLineFrom.AddToChildConnectedNode(node);
                    node.AddToParentConnectedNode(currentNodeGraph.nodeToDrawLineFrom);
                }
            }
        }

        /// <summary>
        /// Clear dragged line
        /// </summary>
        private void ClearDraggedLine()
        {
            currentNodeGraph.nodeToDrawLineFrom = null;
            currentNodeGraph.linePosition = Vector2.zero;
            GUI.changed = true;
        }

        /// <summary>
        /// Draw selection rect and select all node in it
        /// </summary>
        /// <param name="mousePosition"></param>
        private void SelectNodesBySelectionRect(Vector2 mousePosition)
        {
            if (!isScrollWheelDragging)
            {
                return;
            }

            selectionRect = new Rect(mouseScrollClickPosition.x, mouseScrollClickPosition.y,
                mousePosition.x - mouseScrollClickPosition.x, mousePosition.y - mouseScrollClickPosition.y);

            EditorGUI.DrawRect(selectionRect, new Color(0, 0, 0, 0.5f));


            foreach (Node node in currentNodeGraph.nodesList)
            {
                if (selectionRect.Contains(node.rect.position))
                {
                    node.isSelected = true;
                }
            }
        }

        /// <summary>
        /// Return the node that is at the mouse position
        /// </summary>
        /// <param name="mousePosition"></param>
        /// <returns></returns>
        private Node GetHighlightedNode(Vector2 mousePosition)
        {
            if (currentNodeGraph.nodesList.Count == 0)
            {
                return null;
            }

            return currentNodeGraph.nodesList
                .Where(n => n.rect.Contains(mousePosition))
                .ToList()
                .OrderBy(n => n.rect.position.y)
                .Reverse()
                .FirstOrDefault();
        }

        /// <summary>
        /// Show the context menu
        /// </summary>
        /// <param name="mousePosition"></param>
        private void ShowContextMenu(Vector2 mousePosition)
        {
            GenericMenu contextMenu = new GenericMenu();

            contextMenu.AddItem(new GUIContent("Create Sentence Node"), false, CreateNode<SentenceNode>, mousePosition);
            contextMenu.AddItem(new GUIContent("Create Answer Node"), false, CreateNode<AnswerNode>, mousePosition);
            contextMenu.AddItem(new GUIContent("Create Choice Node"), false, CreateNode<ChoiceNode>, mousePosition);
            contextMenu.AddItem(new GUIContent("Create Random Node"), false, CreateNode<RandomNode>, mousePosition);
            contextMenu.AddItem(new GUIContent("Create Set Node"), false, CreateNode<SetNode>, mousePosition);
            contextMenu.AddItem(new GUIContent("Create Trigger Node"), false, CreateNode<TriggerNode>, mousePosition);
            contextMenu.AddSeparator("");
            contextMenu.AddItem(new GUIContent("Select All Nodes"), false, SelectAllNodes, mousePosition);
            
            contextMenu.ShowAsContext();
        }

        /// <summary>
        /// Create node at mouse position and add it to Node Graph asset
        /// </summary>
        /// <param name="mousePositionObject"></param>
        private void CreateNode<T>( object mousePositionObject) where T: Node
        {
            Undo.IncrementCurrentGroup();
            
            var sentenceNode = ScriptableUndo.CreateScriptable<T>(currentNodeGraph);
            InitialiseNode(mousePositionObject, sentenceNode, typeof(T).Name);
        }

        /// <summary>
        /// Select all nodes in node editor
        /// </summary>
        /// <param name="userData"></param>
        private void SelectAllNodes(object userData)
        {
            currentNodeGraph.nodesList.ForEach(n => n.isSelected = true);

            GUI.changed = true;
        }

        /// <summary>
        /// Remove all selected nodes
        /// </summary>
        /// <param name="userData"></param>
        private void RemoveSelectedNodes(object userData)
        {
            Undo.IncrementCurrentGroup();
            
            Queue<Node> nodeDeletionQueue = new Queue<Node>();

            foreach (Node node in currentNodeGraph.nodesList)
            {
                if (node.isSelected)
                {
                    nodeDeletionQueue.Enqueue(node);
                }
            }
            
            while (nodeDeletionQueue.Count > 0)
            {
                Node nodeToDelete = nodeDeletionQueue.Dequeue();
                
                currentNodeGraph.nodesList.Remove(nodeToDelete);
                
                ScriptableUndo.DeleteScriptable(nodeToDelete);
            }
            
            AssetDatabase.SaveAssets();
            
            RefreshNodesList();
            
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        }

        /// <summary>
        /// Create Node at mouse position and add it to Node Graph asset
        /// </summary>
        /// <param name="mousePositionObject"></param>
        /// <param name="node"></param>
        /// <param name="nodeName"></param>
        private void InitialiseNode(object mousePositionObject, Node node, string nodeName)
        {
            Vector2 mousePosition = (Vector2)mousePositionObject;

            currentNodeGraph.nodesList.Add(node);

            node.Initialise(new Rect(mousePosition, new Vector2(nodeWidth, nodeHeight)), nodeName, currentNodeGraph);

            AssetDatabase.SaveAssets();
            
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
            
            RefreshNodesList();
        }

        /// <summary>
        /// Chance current node graph and draw the new one
        /// </summary>
        private void ChangeEditorWindowOnSelection()
        {
            DialogNodeGraph nodeGraph = Selection.activeObject as DialogNodeGraph;

            if (nodeGraph != null)
            {
                currentNodeGraph = nodeGraph;
                GUI.changed = true;
            }
        }
        
        private void RefreshNodesList()
        {
            if (currentNodeGraph != null)
            {
                currentNodeGraph.nodesList = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(currentNodeGraph))
                    .OfType<Node>()
                    .ToList();
            }
        }
    }
}